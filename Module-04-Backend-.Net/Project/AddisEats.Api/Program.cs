using AddisEats.Api.AI;
using AddisEats.Api.Background;
using AddisEats.Api.Authorization.Handlers;
using AddisEats.Api.Errors;
using AddisEats.Api.Filters;
using AddisEats.Api.Middleware;
using AddisEats.Api.Models;
using AddisEats.Api.Notifications;
using AddisEats.Api.Models.Auth;
using AddisEats.Api.Services;
using AddisEats.Api.Services.Auth;
using AddisEats.Api.Services.Uploads;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Limit incoming request bodies to 2 MB and hide server information.
builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false;
    options.Limits.MaxRequestBodySize = 2 * 1024 * 1024;
});

// Validate JWT configuration at startup.
builder.Services
    .AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .Validate(options =>
        !string.IsNullOrWhiteSpace(options.Issuer) &&
        !string.IsNullOrWhiteSpace(options.Audience) &&
        Encoding.UTF8.GetByteCount(options.SigningKey) >= 32 &&
        options.AccessTokenMinutes > 0 &&
        options.RefreshTokenDays > 0 &&
        options.ClockSkewSeconds >= 0,
        "JWT configuration is incomplete or invalid.")
    .ValidateOnStart();

// Password hashing and authentication service.
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddSingleton<AuthService>();

// JWT authentication.
var jwtOptions = builder.Configuration
    .GetSection(JwtOptions.SectionName)
    .Get<JwtOptions>() ?? new JwtOptions();

var signingKey = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(jwtOptions.SigningKey));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

                    options.Events ??= new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents();
            options.Events.OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var requestPath = context.HttpContext.Request.Path;

                if (!string.IsNullOrEmpty(accessToken) &&
                    requestPath.StartsWithSegments("/hubs"))
                {
                    context.Token = accessToken;
                }

                return Task.CompletedTask;
            };
options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(jwtOptions.ClockSkewSeconds),
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });

// Authorization policies.
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy =
        new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();

    options.AddPolicy("VerifiedRestaurant", policy =>
    {
        policy.RequireRole("Restaurant");
        policy.RequireClaim("verified", "true");
    });
});

builder.Services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler,
    OrderOwnerHandler>();
builder.Services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler,
    RestaurantOrderAuthorizationHandler>();
builder.Services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler,
    CourierOrderAuthorizationHandler>();
builder.Services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler,
    RestaurantAuthorizationHandler>();

// Rate limiting: 5 authentication requests and 10 order requests per minute.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.OnRejected = (context, cancellationToken) =>
    {
        context.HttpContext.Response.Headers["Retry-After"] = "60";
        return ValueTask.CompletedTask;
    };

    options.AddPolicy("auth", httpContext =>
    {
        var key = httpContext.Connection.RemoteIpAddress?.ToString()
            ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(
            key,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            });
    });

    options.AddPolicy("orders", httpContext =>
    {
        // Authentication runs before the rate limiter in the pipeline.
        var key = httpContext.User.FindFirst("sub")?.Value
            ?? httpContext.Connection.RemoteIpAddress?.ToString()
            ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(
            key,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            });
    });
});

// MVC controllers and global audit filter.
builder.Services.AddScoped<AuditActionFilter>();

builder.Services
    .AddControllers(options =>
    {
        options.Filters.AddService<AuditActionFilter>();
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy =
            JsonNamingPolicy.CamelCase;

        options.JsonSerializerOptions.DefaultIgnoreCondition =
            JsonIgnoreCondition.WhenWritingNull;

        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());

        // Reject unexpected request properties instead of silently accepting them.
        options.JsonSerializerOptions.UnmappedMemberHandling =
            JsonUnmappedMemberHandling.Disallow;
    });

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value!.Errors
                    .Select(error =>
                        string.IsNullOrWhiteSpace(error.ErrorMessage)
                            ? "The supplied value is invalid."
                            : error.ErrorMessage)
                    .ToArray());

        var problem = ApiProblems.Create(
            context.HttpContext,
            StatusCodes.Status400BadRequest,
            "VALIDATION_FAILED",
            "One or more validation errors occurred.",
            "The request contains invalid or missing values.",
            errors);

        return new BadRequestObjectResult(problem);
    };
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Addis Eats API",
        Version = "v1",
        Description = "Ordering and delivery for restaurants in Addis Ababa."
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter a valid access token."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Application services.
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IOrderService, OrderService>();

// Day 67: AI complaint classification.
// AI is disabled unless Ai:Enabled is explicitly set to true.
builder.Services.AddSingleton<IComplaintEventQueue, ComplaintEventQueue>();
builder.Services.AddMemoryCache();

builder.Services.AddHttpClient<HostedAiClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddScoped<IAiClient>(services =>
{
    var configuration = services.GetRequiredService<IConfiguration>();

    return configuration.GetValue<bool>("Ai:Enabled")
        ? services.GetRequiredService<HostedAiClient>()
        : new FakeAiClient();
});

builder.Services.AddScoped<ComplaintClassificationService>();
builder.Services.AddScoped<ComplaintClassificationProcessor>();

// Day 65: development-only file-based notifications.
builder.Services.AddSingleton<IOrderEventQueue, OrderEventQueue>();
builder.Services.AddSingleton<IEmailSender, FileEmailSender>();
builder.Services.AddSingleton<INotificationChannel, FileEmailChannel>();
builder.Services.AddSingleton<INotificationChannel, FileSmsChannel>();
builder.Services.AddSingleton<NotificationDispatcher>();
builder.Services.AddSingleton<NotificationTemplateRenderer>();
builder.Services.AddScoped<OrderNotificationProcessor>();
builder.Services.AddHostedService<NotificationWorker>();

// Day 68: scheduled maintenance jobs.
builder.Services.AddScoped<OrphanedFileSweeper>();
builder.Services.AddHostedService<OrphanCleanupWorker>();
builder.Services.AddHostedService<RestaurantDailyDigestWorker>();

// Day 68: thread-safe concurrency demonstration.
builder.Services.AddSingleton<RequestCounter>();
builder.Services.AddSingleton<IFileStorage, LocalFileStorage>();

// CORS origins are supplied through configuration.
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
            .WithHeaders("Authorization", "Content-Type");
    });
});

builder.Services.AddSignalR();

var app = builder.Build();

// Exception handling wraps the downstream request pipeline.
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Add security headers to API responses.
app.UseMiddleware<SecurityHeadersMiddleware>();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();

app.UseCors("frontend");

app.UseMiddleware<QueryParameterValidationMiddleware>();

// Authentication must run before rate limiting so order requests can be
// partitioned by the authenticated subject claim.
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.UseStatusCodePages(async statusContext =>
{
    var context = statusContext.HttpContext;

    if (context.Response.StatusCode == 404)
    {
        await ApiProblems.WriteAsync(
            context,
            404,
            "ROUTE_NOT_FOUND",
            "Route not found",
            "The requested API route does not exist.");
    }
});

// Existing admin API-key branch.
app.Map("/admin", admin =>
{
    admin.UseMiddleware<ApiKeyMiddleware>();

    admin.Run(async context =>
    {
        context.Response.ContentType = "text/plain";
        await context.Response.WriteAsync("Admin branch reached.");
    });
});

app.MapControllers();
app.MapHub<AddisEats.Api.Hubs.OrderHub>("/hubs/orders");

app.Run();


