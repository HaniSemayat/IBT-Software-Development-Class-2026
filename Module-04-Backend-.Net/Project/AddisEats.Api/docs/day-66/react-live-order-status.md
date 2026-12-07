# React Client: Live Order Status

This guide explains how a React client can subscribe to Addis Eats order status updates using SignalR.

## Install the client package

```bash
npm install @microsoft/signalr
```

## Create a connection

```javascript
import * as signalR from "@microsoft/signalr";

export function createOrderConnection(accessToken) {
    return new signalR.HubConnectionBuilder()
        .withUrl("https://your-api-domain/hubs/orders", {
            accessTokenFactory: () => accessToken
        })
        .withAutomaticReconnect([0, 2000, 5000, 10000])
        .configureLogging(signalR.LogLevel.Information)
        .build();
}
```

The token factory supplies the access token when SignalR establishes or reconnects a connection. The API accepts the `access_token` query parameter only for `/hubs` requests.

Use HTTPS in production.

## Subscribe to an order

```javascript
const connection = createOrderConnection(accessToken);

connection.on("OrderStatusChanged", (update) => {
    console.log("Order:", update.orderId);
    console.log("New status:", update.status);

    // Update the order status in your application state.
});

await connection.start();
await connection.invoke("Watch", orderId);
```

## Reconnection and cleanup

A successful reconnection creates a new connection. The new connection must join its order group again.

```javascript
connection.onreconnected(async () => {
    try {
        await connection.invoke("Watch", orderId);

        // Fetch the latest order from the normal HTTP API.
        // SignalR is a notification channel, not the source of truth.
        await refreshOrderFromApi(orderId);
    } catch (error) {
        console.error("Could not restore order subscription:", error);
    }
});
```

When a component no longer needs the connection:

```javascript
connection.off("OrderStatusChanged");
await connection.stop();
```

In React, manage the connection lifecycle inside `useEffect` and return a cleanup function. Avoid creating duplicate connections during re-renders.

## Important design rules

- Fetch the initial order through the normal HTTP API.
- Use SignalR for live status notifications.
- Rejoin the order group after reconnection.
- Fetch the order again after reconnecting to recover missed updates.
- Do not expose JWT tokens in application logs.
- Handle authorization failures and expired tokens.
- Never treat a SignalR event as proof that a database update succeeded.
