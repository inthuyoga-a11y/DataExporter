# DataExporter

Second Interview Project Task 2 IS2

## Overview

DataExporter is a small RESTful API implemented in .NET 6.  
It manages insurance policies and any notes brokers might have added to the policies.  
It also provides a way to query and map the data to a format an external system might require for importing.

## API Endpoints

### 1. `GET /api/policies/{id}`

- Returns a single policy by ID, including its associated notes.
- Logic errors in this endpoint and in the service function `ReadPolicyAsync` were identified and fixed. Improvements include better error handling, null checks, and optimized data retrieval.

### 2. `GET /api/policies`

- Returns all existing policies, including their notes.

### 3. `POST /api/policies`

- Creates a new policy from the provided DTO.
- Returns the created policy as a read DTO if successful.
- Handles validation for adding policies and reporting issues in the request.

### 4. `GET /api/export?startDate={startDate}&endDate={endDate}`

- Returns all policies whose start dates fall within the given range.
- Includes all notes associated with the selected policies.
- Maps data to the `ExportDto` format for external system compatibility.

## Data Model

- **Policy**
  - Represents an insurance policy.
  - Has a one-to-many relationship with **Note**.

- **Note**
  - Represents a broker note associated with a policy.
  - Configured in `ExporterDbContext` with proper relationships and seeded with sample notes.

## Database Configuration

- `ExporterDbContext` now includes configuration for the `Note` entity.
- Ensures proper one-to-many relationship between Policy and Note.
- Database is seeded with several sample notes for testing.

## Testing

You can test the API using **Postman**.

### Postman Testing Guidelines

1. Open Postman and create a new collection for DataExporter.
2. Add requests for each endpoint:
    - `GET /api/policies` to retrieve all policies.
    - `GET /api/policies/{id}` to retrieve a specific policy.
    - `POST /api/policies` to create a new policy (use a suitable JSON body).
    - `GET /api/ExportPolicies?startDate={startDate}&endDate={endDate}` to export policies in a date range.
3. Set the request type and URL for each endpoint.
4. For POST requests, use the “Body” tab and select “raw” > “JSON” format for your data.
5. Send requests and verify the response data in the Postman interface.
6. Optionally, save your requests in a collection and export it for sharing or future testing.

## Remarks

- Tasks were completed in any order.
- All endpoints were tested using Postman.

