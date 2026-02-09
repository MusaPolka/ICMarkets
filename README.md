# ICMarkets Blockchain API

## Overview
This project is a production-ready clean architecture Web API that fetches and stores blockchain network data (ETH, DASH, BTC mainnet, BTC testnet, LTC) from BlockCypher. The API persists snapshots with timestamps for historical tracking and inspection. Built with SOLID principles, the application leverages Dependency Injection, MediatR for CQRS pattern, FluentValidation, structured logging, and async/await throughout.

## Features
- **Fetch & Store Blockchain Snapshots** from BlockCypher API:
  - Ethereum (ETH) mainnet
  - Dash (DASH) mainnet
  - Bitcoin (BTC) mainnet
  - Bitcoin (BTC) testnet3
  - Litecoin (LTC) mainnet
- **Complete Data Persistence**: Stores full blockchain snapshot including:
  - Block height, hash, time, and previous hash
  - Network health metrics (peer count, unconfirmed transactions)
  - Fee data (high, medium, low priority)
  - Gas prices (for Ethereum)
  - Fork information when available
  - Raw JSON response for full data fidelity
- **Historical Tracking**: All snapshots include `CreatedAt` timestamp for audit trail
- **Paginated History API**: Query historical snapshots with skip/take pagination
- **Comprehensive Swagger Documentation**: Interactive API documentation with XML comments
- **CQRS Pattern**: Commands and Queries with MediatR handlers
- **Validation Pipeline**: FluentValidation integrated into MediatR pipeline
- **Logging Pipeline**: Structured logging via MediatR pipeline behavior
- **Global Exception Handling**: Centralized error handling middleware
- **CORS Support**: Configurable cross-origin resource sharing
- **Auto-migrations**: Database automatically migrates on startup in development mode

## Architecture

### Project Structure
The solution follows **Clean Architecture** with clear separation of concerns:

- **ICMarkets.Domain**: Core business logic and entities
  - Entities: `BlockchainSnapshot`, `BaseEntity`
  - Value Objects: `NetworkHealth`, `FeeData`, `GasPrice`, `ForkInfo`
  - Enums: `NetworkType` (ETH, DASH, BTC_MAIN, BTC_TEST3, LTC)
  - Interfaces: `IBlockchainSnapshotRepository`, `IUnitOfWork`
  - Exceptions: Domain-specific exceptions for validation and error handling

- **ICMarkets.Application**: Application business logic
  - **CQRS Pattern** with MediatR:
    - Commands: `FetchLatestSnapshotCommand` - fetches and stores new snapshot
    - Queries: `GetSnapshotHistoryQuery`, `GetSnapshotByIdQuery`
  - DTOs: `BlockchainSnapshotDto`, `PagedResultDto`, `NetworkHealthDto`, `FeeDataDto`, `GasPriceDto`
  - AutoMapper Profiles: Entity to DTO mapping
  - Pipeline Behaviors: 
    - `ValidationPipelineBehavior` - FluentValidation integration
    - `LoggingPipelineBehavior` - Structured logging for all requests
  - Interfaces: `IBlockCypherService`

- **ICMarkets.Infrastructure**: External concerns
  - Persistence: Entity Framework Core with SQLite (default)
  - Repositories: `BlockchainSnapshotRepository` implementing repository pattern
  - Unit of Work: Transaction management
  - Services: `BlockCypherService` - HTTP integration with BlockCypher API
  - Migrations: EF Core database migrations

- **ICMarkets.WebAPI**: Presentation layer
  - Controllers: `BlockchainsController`, `HealthController`
  - Middleware: `GlobalExceptionHandler`
  - Configuration: Swagger/OpenAPI, CORS, dependency injection setup

### Design Patterns
- **CQRS** (Command Query Responsibility Segregation) via MediatR
- **Repository Pattern** for data access abstraction
- **Unit of Work** for transaction management
- **Dependency Injection** throughout all layers
- **Pipeline Pattern** for cross-cutting concerns (validation, logging)
- **Factory Pattern** for entity creation

## Tech Stack
- **.NET 9.0** - Latest .NET platform
- **ASP.NET Core Web API** - RESTful API framework
- **Entity Framework Core 9.0** - ORM with SQLite provider
- **MediatR** - CQRS and mediator pattern implementation
- **AutoMapper** - Object-to-object mapping
- **FluentValidation** - Input validation with fluent syntax
- **Serilog** (or Microsoft.Extensions.Logging) - Structured logging
- **Swashbuckle (Swagger)** - OpenAPI documentation
- **SQLite** - Lightweight embedded database (default, easily swappable)
- **HttpClientFactory** - Resilient HTTP client management

## Getting Started

### Prerequisites
- **.NET 9.0 SDK** or later
- **Docker** (optional, for containerized deployment)

### Clone the Repository
```bash
git clone <repository-url>
cd ICMarkets
```

### Configuration
Update [appsettings.json](src/ICMarkets.WebAPI/appsettings.json) as needed:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=blockchain.db"
  },
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:3000",
      "https://localhost:5001"
    ]
  }
}
```

### Build and Run

#### Restore dependencies and build:
```bash
dotnet restore
dotnet build
```

#### Run the API:
```bash
dotnet run --project src/ICMarkets.WebAPI
```

The API will start on:
- HTTPS: `https://localhost:5001`
- HTTP: `http://localhost:5000`

#### Access Swagger UI:
Navigate to `https://localhost:5001/swagger` to explore and test the API endpoints.

### Database
- **Default**: SQLite with file `blockchain.db` created automatically
- **Auto-migrations**: Database schema is automatically applied on startup in Development mode
- **Manual migrations**: To manually apply migrations:
  ```bash
  dotnet ef database update --project src/ICMarkets.Infrastructure --startup-project src/ICMarkets.WebAPI
  ```

### Switching Database Provider
To use SQL Server, PostgreSQL, or other providers:
1. Update the connection string in `appsettings.json`
2. Change the EF Core provider in `ICMarkets.Infrastructure.csproj`
3. Update the `AddInfrastructure` method in [DependencyInjection.cs](src/ICMarkets.Infrastructure/DependencyInjection.cs)


## Docker Deployment

### Build Docker Image:
```bash
docker build -t icmarkets-api .
```

### Run Container:
```bash
docker run -p 8080:8080 icmarkets-api
```

### Access the API:
- Swagger UI: `http://localhost:8080/swagger`
- Health Check: `http://localhost:8080/health`

**Note**: Ensure the Dockerfile is configured for the correct ASP.NET Core runtime.

## Testing

Currently, the project structure supports testing with dedicated test projects (to be implemented):
- **Unit Tests**: Test domain logic, handlers, and services in isolation
- **Integration Tests**: Test repository and database interactions
- **Functional Tests**: Test API endpoints end-to-end

To run tests (once implemented):
```bash
dotnet test
```

## API Endpoints

### Blockchain Snapshots

#### 1. Fetch and Store Latest Snapshot
```http
POST /api/blockchains/{network}/snapshots
```
**Parameters:**
- `network` (path): Network identifier - `eth`, `dash`, `btc`, `btc_test3`, or `ltc`

**Response:** `201 Created` with the newly created snapshot
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "network": "ETH",
  "height": 12345678,
  "hash": "0x1234...",
  "time": "2026-02-09T10:30:00Z",
  "createdAt": "2026-02-09T10:30:05Z",
  "health": { "peerCount": 8, "unconfirmedCount": 2500 },
  "fees": { "high": 50, "medium": 30, "low": 15 },
  "gas": { "standard": 21000, "fast": 25000 }
}
```

#### 2. Get Latest Snapshot (from database)
```http
GET /api/blockchains/{network}/snapshots/latest
```
**Parameters:**
- `network` (path): Network identifier

**Response:** `200 OK` with the most recent snapshot for the network

#### 3. Get Snapshot History (paginated)
```http
GET /api/blockchains/{network}/snapshots?skip=0&take=20
```
**Parameters:**
- `network` (path): Network identifier
- `skip` (query, optional): Number of records to skip (default: 0)
- `take` (query, optional): Number of records to return (default: 20, max: 100)

**Response:** `200 OK` with paginated results
```json
{
  "items": [ /* array of snapshots */ ],
  "totalCount": 150,
  "skip": 0,
  "take": 20
}
```

#### 4. Get Snapshot by ID
```http
GET /api/blockchains/snapshots/{id}
```
**Parameters:**
- `id` (path): Snapshot GUID

**Response:** `200 OK` with the snapshot details

### Health Check
```http
GET /health
```
**Response:** `200 OK` - API health status

### Supported Networks
- **eth** - Ethereum Mainnet
- **dash** - Dash Mainnet
- **btc** - Bitcoin Mainnet
- **btc_test3** - Bitcoin Testnet3
- **ltc** - Litecoin Mainnet

## Key Implementation Details

### CQRS with MediatR
All business operations are handled through MediatR requests:
- **Commands**: `FetchLatestSnapshotCommand` - mutates state by fetching and storing data
- **Queries**: `GetSnapshotHistoryQuery`, `GetSnapshotByIdQuery` - read-only operations

### Validation Pipeline
FluentValidation is integrated into the MediatR pipeline via `ValidationPipelineBehavior`, automatically validating:
- Pagination parameters (skip >= 0, take between 1-100)
- Network type validity
- Required fields

### Logging Pipeline
`LoggingPipelineBehavior` provides structured logging for every MediatR request, including:
- Request type and parameters
- Execution time
- Success/failure status

### Exception Handling
`GlobalExceptionHandler` middleware centralizes error handling:
- Domain exceptions return appropriate HTTP status codes
- Validation errors return 400 Bad Request with details
- Unhandled exceptions return 500 Internal Server Error (details hidden in production)

### Entity Framework Configuration
- **Value Objects** stored as owned entities (complex types)
- **Enums** stored as integers with conversion
- **Raw JSON** preserved for complete data fidelity
- **Indexes** on commonly queried fields (Network, CreatedAt)
- **Timestamps** automatically managed via `BaseEntity`

### BlockCypher Integration
`BlockCypherService` handles:
- HTTP client configuration with base URL `https://api.blockcypher.com/v1`
- Network-to-endpoint mapping (e.g., ETH → `/eth/main`)
- Response validation (chain name verification)
- Error handling for API failures
- Deserialization with case-insensitive property matching

### Data Persistence
All blockchain snapshots include:
- Core blockchain data (height, hash, timestamps)
- Network health metrics (peer count, unconfirmed transactions)
- Fee data (high, medium, low priority fees)
- Gas prices (for Ethereum)
- Fork information when available
- Complete raw JSON response for data fidelity
- Automatic `CreatedAt` timestamp for audit trail

## Development Workflow

### Adding New Networks
1. Add network to `NetworkType` enum in [Domain/Enums/NetworkType.cs](src/ICMarkets.Domain/Enums/NetworkType.cs)
2. Update `NetworkTypeExtensions` for parsing and URL mapping
3. Run migration to support new enum value

### Adding New Endpoints
1. Create command/query in Application layer
2. Create handler implementing `IRequestHandler<TRequest, TResponse>`
3. Add validation if needed via `AbstractValidator<T>`
4. Add controller action in `BlockchainsController`

## Notes
- All timestamps are stored in UTC
- Async/await used throughout for scalability
- AutoMapper handles entity-to-DTO conversions
- FluentValidation ensures request validation
- Global exception handler provides consistent error responses
- CORS configured for local development (customizable in appsettings.json)

## Future Enhancements
- **Comprehensive Test Suite**: Unit, integration, and functional tests
- **Caching Layer**: Redis or MemoryCache for frequently accessed data
- **Background Jobs**: Scheduled snapshot fetching via hosted service
- **Rate Limiting**: Protect API from excessive requests
- **Authentication & Authorization**: Secure endpoints with JWT or API keys
- **Monitoring & Metrics**: Application Insights or Prometheus integration
- **API Versioning**: Support multiple API versions
- **GraphQL Support**: Alternative query interface
- **Webhook Notifications**: Real-time updates for new snapshots