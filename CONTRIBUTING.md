# Contributing to MarkItDown API

Thank you for your interest in contributing to MarkItDown API! This document provides guidelines and instructions for contributing.

## Code of Conduct

Please be respectful and constructive in all interactions. We welcome contributors of all experience levels.

## Getting Started

1. Fork the repository
2. Clone your fork: `git clone https://github.com/YOUR-USERNAME/MarkItDownAPI.git`
3. Run the installation script: `.\Install.ps1`
4. Create a feature branch: `git checkout -b feature/your-feature-name`

## Development Setup

### Prerequisites

- Windows 10/11 or Windows Server
- .NET 8 SDK
- Python 3.10+ with MarkItDown installed
- Visual Studio 2022 or VS Code

### Running Locally

```powershell
.\start-dev.ps1
```

This starts the API at https://localhost:5001 with Scalar documentation.

## Making Changes

### Code Style

- Follow the `.editorconfig` settings
- Use file-scoped namespaces
- Write XML documentation for all public members
- All documentation must be in English

### Architecture Guidelines

This project follows Clean Architecture:

- **Domain**: Entities and enums only, no dependencies
- **Application**: CQRS commands/queries, validators, interfaces
- **Infrastructure**: External services (Python.NET integration)
- **API**: Controllers, middleware, configuration

### CQRS Pattern

- Use `IRequest<T>` for commands and queries
- Create separate files for Command, Handler, and Validator
- Place validators alongside their commands/queries

### Validation

- Use FluentValidation for all input validation
- Do NOT use DataAnnotations
- Include meaningful error messages

### Logging

- Use Serilog structured logging
- Use appropriate log levels (Debug, Information, Warning, Error)
- Never log sensitive data (API keys, passwords)

## Testing

### Running Tests

```powershell
dotnet test
```

### Writing Tests

- Use xUnit for test framework
- Use Moq for mocking
- Use FluentAssertions for assertions
- Follow naming convention: `MethodName_Scenario_ExpectedResult`

Example:
```csharp
[Fact]
public async Task Handle_ValidCommand_ReturnsSuccessResult()
{
    // Arrange
    ...
    
    // Act
    var result = await handler.Handle(command, CancellationToken.None);
    
    // Assert
    result.IsSuccess.Should().BeTrue();
}
```

## Submitting Changes

### Commit Messages

Use conventional commits format:

- `feat: add new endpoint for batch conversion`
- `fix: resolve Python path detection on Windows Server`
- `docs: update README with IIS deployment steps`
- `refactor: extract validation logic to separate class`
- `test: add unit tests for URL validation`

### Pull Request Process

1. Update documentation if needed
2. Add/update tests for new functionality
3. Update CHANGELOG.md with your changes
4. Ensure all tests pass: `dotnet test`
5. Ensure build succeeds: `dotnet build`
6. Submit PR with clear description of changes

### PR Description Template

```markdown
## Description
Brief description of changes

## Type of Change
- [ ] Bug fix
- [ ] New feature
- [ ] Breaking change
- [ ] Documentation update

## Testing
- [ ] Unit tests added/updated
- [ ] Integration tests added/updated
- [ ] Manual testing performed

## Checklist
- [ ] Code follows project style guidelines
- [ ] Documentation updated
- [ ] CHANGELOG.md updated
- [ ] All tests passing
```

## Reporting Issues

### Bug Reports

Include:
- Clear description of the issue
- Steps to reproduce
- Expected vs actual behavior
- Environment details (OS, .NET version, Python version)
- Relevant log output

### Feature Requests

Include:
- Clear description of the feature
- Use case / motivation
- Proposed implementation (if any)

## Questions?

Open an issue with the `question` label for any questions about contributing.
