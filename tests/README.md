# ICMarkets Test Suite

This folder contains comprehensive tests for the ICMarkets Blockchain API solution, organized by layer and test type.

## Test Projects

### 1. ICMarkets.Domain.UnitTests
**Purpose**: Test pure domain logic without external dependencies

**What to test**:
- Entity factory methods and business rules
- Value object creation and validation
- Domain exceptions
- Extension methods

**Sample Tests**:
- `BlockchainSnapshotTests.cs` - Entity creation and validation
- `NetworkHealthTests.cs` - Value object behavior
- `FeeDataTests.cs` - Fee data validation
- `NetworkTypeExtensionsTests.cs` - Network type parsing

**Dependencies**:
- xUnit
- FluentAssertions
- ICMarkets.Domain

---

### 2. ICMarkets.Application.UnitTests
**Purpose**: Test application logic (handlers, validators) with mocked dependencies

**What to test**:
- MediatR command and query handlers
- FluentValidation validators
- AutoMapper profiles
- Pipeline behaviors

**Sample Tests**:
- `FetchLatestSnapshotCommandHandlerTests.cs` - Command handler with mocked repository and service
- `GetSnapshotHistoryQueryHandlerTests.cs` - Query handler with pagination
- `GetSnapshotHistoryQueryValidatorTests.cs` - FluentValidation rules

**Dependencies**:
- xUnit
- FluentAssertions
- Moq (for mocking)
- ICMarkets.Application
- ICMarkets.Domain

---

### 3. ICMarkets.Infrastructure.IntegrationTests
**Purpose**: Test infrastructure components with real dependencies (database, HTTP)

**What to test**:
- Repository implementations
- Entity Framework Core configurations
- Database queries and persistence
- Unit of Work pattern

**Sample Tests**:
- `BlockchainSnapshotRepositoryTests.cs` - CRUD operations, pagination, filtering
- `UnitOfWorkTests.cs` - Transaction management

**Test Fixtures**:
- `DatabaseFixture.cs` - Provides in-memory database instances

**Dependencies**:
- xUnit
- FluentAssertions
- Moq
- EF Core InMemory/SQLite
- ICMarkets.Infrastructure
- ICMarkets.Domain

---

### 4. ICMarkets.WebAPI.FunctionalTests
**Purpose**: Test API endpoints end-to-end with real HTTP requests

**What to test**:
- Controller endpoints
- Request/response serialization
- HTTP status codes
- Middleware behavior
- Full request pipeline

**Sample Tests**:
- `BlockchainsControllerTests.cs` - API endpoint behavior, validation, error handling
- `HealthControllerTests.cs` - Health check endpoint

**Test Fixtures**:
- `CustomWebApplicationFactory.cs` - Configures in-memory test server with test database

**Dependencies**:
- xUnit
- FluentAssertions
- Microsoft.AspNetCore.Mvc.Testing
- EF Core InMemory
- ICMarkets.WebAPI

---

## Running Tests

### Run All Tests
```bash
dotnet test
```

### Run Specific Test Project
```bash
dotnet test tests/ICMarkets.Domain.UnitTests
dotnet test tests/ICMarkets.Application.UnitTests
dotnet test tests/ICMarkets.Infrastructure.IntegrationTests
dotnet test tests/ICMarkets.WebAPI.FunctionalTests
```

### Run with Code Coverage
```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

### Run Specific Test
```bash
dotnet test --filter "FullyQualifiedName~BlockchainSnapshotTests"
```

---

## Test Best Practices

### Naming Convention
```
MethodName_Scenario_ExpectedBehavior
```

Examples:
- `Create_WithValidData_ShouldCreateSnapshot`
- `Handle_WithInvalidNetwork_ShouldThrowException`
- `GetLatest_WithoutData_ShouldReturn404`

### AAA Pattern (Arrange-Act-Assert)
All tests follow the Arrange-Act-Assert pattern for clarity:

```csharp
[Fact]
public async Task Example_Test()
{
    // Arrange - Set up test data and dependencies
    var input = "test";
    
    // Act - Execute the method under test
    var result = await _handler.Handle(input);
    
    // Assert - Verify the expected outcome
    result.Should().NotBeNull();
}
```

### Using FluentAssertions
Prefer FluentAssertions for readable assertions:

```csharp
result.Should().NotBeNull();
result.Items.Should().HaveCount(3);
snapshot.Network.Should().Be(NetworkType.ETH);
response.StatusCode.Should().Be(HttpStatusCode.OK);
```

### Test Data
- Use realistic test data where possible
- Avoid magic numbers - use constants or variables
- Create helper methods for common test data creation

---

## Test Coverage Goals

| Layer | Target Coverage |
|-------|----------------|
| Domain | 90%+ |
| Application | 85%+ |
| Infrastructure | 75%+ |
| WebAPI | 70%+ |

---

## Adding New Tests

### When to Add Tests

**Always test**:
- New entities and value objects
- New handlers (commands and queries)
- New validators
- New API endpoints
- Complex business logic

**Consider testing**:
- Extension methods
- Mapping configurations
- Custom middleware

### Test Structure Template

```csharp
namespace ICMarkets.[Layer].UnitTests.[Folder];

public class [ClassUnderTest]Tests
{
    private readonly Mock<IDependency> _dependencyMock;
    private readonly [ClassUnderTest] _sut; // System Under Test

    public [ClassUnderTest]Tests()
    {
        _dependencyMock = new Mock<IDependency>();
        _sut = new [ClassUnderTest](_dependencyMock.Object);
    }

    [Fact]
    public async Task Method_Scenario_ExpectedBehavior()
    {
        // Arrange
        
        // Act
        
        // Assert
    }
}
```

---

## Troubleshooting

### Common Issues

**Tests fail with "Database already exists"**
- Ensure DatabaseFixture creates unique database names
- Use `Guid.NewGuid()` for in-memory database names

**Functional tests fail with connection errors**
- Check CustomWebApplicationFactory configuration
- Ensure test environment is set correctly

**Mocking issues**
- Verify mock setup returns expected types
- Use `.VerifyAll()` to ensure all setups are used

---

## Resources

- [xUnit Documentation](https://xunit.net/)
- [FluentAssertions Documentation](https://fluentassertions.com/)
- [Moq Documentation](https://github.com/moq/moq4)
- [EF Core Testing](https://learn.microsoft.com/en-us/ef/core/testing/)
- [ASP.NET Core Integration Tests](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests)
