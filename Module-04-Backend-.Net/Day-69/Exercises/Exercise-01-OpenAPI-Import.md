# Exercise 1 – Import OpenAPI and Organize the Collection

## Objective

Import the API specification into Postman and organize the generated requests into a structured collection.

## Implementation

- OpenAPI specification: `docs/openapi.json`
- Postman collection: `tests/AddisEats.postman_collection.json`

The collection is organized into numbered folders:

- `00 Setup`
- `01 Restaurants`
- `02 Orders`
- `03 Security`
- `99 Teardown`

Requests are named to identify their operations and expected outcomes.

## Import Limitations

Importing an OpenAPI document generates requests from the documented API paths, methods, and parameters. However, it does not automatically create all regression assertions, authentication workflows, dynamic variables, setup scripts, or teardown operations. These require additional Postman configuration.

## Result

The organized Postman collection is available and runnable through Newman.