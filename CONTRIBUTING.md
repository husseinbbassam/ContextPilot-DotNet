# Contributing to ContextPilot-DotNet

Thank you for your interest in contributing to ContextPilot-DotNet! This document provides guidelines and instructions for contributing.

## Code of Conduct

We expect all contributors to:
- Be respectful and inclusive
- Provide constructive feedback
- Focus on what is best for the community
- Show empathy towards other community members

## Getting Started

### Prerequisites
- .NET 10.0 SDK or later
- Git
- Your favorite IDE (Visual Studio 2022, VS Code, or Rider)

### Fork and Clone
1. Fork the repository on GitHub
2. Clone your fork locally:
   ```bash
   git clone https://github.com/YOUR-USERNAME/ContextPilot-DotNet.git
   cd ContextPilot-DotNet
   ```

3. Add the upstream repository:
   ```bash
   git remote add upstream https://github.com/husseinbbassam/ContextPilot-DotNet.git
   ```

### Build and Test
```bash
dotnet restore
dotnet build
dotnet test
```

## Development Workflow

### 1. Create a Branch
Always create a new branch for your work:
```bash
git checkout -b feature/your-feature-name
# or
git checkout -b fix/issue-number-description
```

Branch naming conventions:
- `feature/` - New features
- `fix/` - Bug fixes
- `docs/` - Documentation changes
- `refactor/` - Code refactoring
- `test/` - Test additions or modifications

### 2. Make Your Changes

#### Code Style
- Follow Microsoft's C# coding conventions
- Use meaningful variable and method names
- Keep methods focused and small
- Add XML documentation comments for public APIs
- Use `async`/`await` for I/O operations
- Always pass `CancellationToken` in async methods

Example:
```csharp
/// <summary>
/// Processes the user's chat message and generates a response
/// </summary>
/// <param name="message">The user's message</param>
/// <param name="cancellationToken">Cancellation token</param>
/// <returns>The agent's response</returns>
public async Task<AgentResponse> ProcessMessageAsync(
    string message, 
    CancellationToken cancellationToken = default)
{
    // Implementation
}
```

#### Testing Requirements
- Write unit tests for all new functionality
- Ensure existing tests pass
- Aim for >80% code coverage
- Use descriptive test names: `MethodName_Scenario_ExpectedBehavior`

Example:
```csharp
[Fact]
public async Task LoadContextDocumentsAsync_WhenDirectoryExists_LoadsMarkdownFiles()
{
    // Arrange
    // Act
    // Assert
}
```

### 3. Commit Your Changes

Write clear, concise commit messages:
```bash
git add .
git commit -m "feat: Add vector search support for context retrieval"
```

Commit message format:
- `feat:` - New feature
- `fix:` - Bug fix
- `docs:` - Documentation changes
- `style:` - Code style changes (formatting, etc.)
- `refactor:` - Code refactoring
- `test:` - Adding or updating tests
- `chore:` - Maintenance tasks

### 4. Keep Your Branch Updated
```bash
git fetch upstream
git rebase upstream/main
```

### 5. Push and Create Pull Request
```bash
git push origin feature/your-feature-name
```

Then create a Pull Request on GitHub with:
- Clear title and description
- Reference to related issues
- Screenshots (if UI changes)
- Test results

## Pull Request Guidelines

### PR Checklist
Before submitting a PR, ensure:
- [ ] Code builds without errors
- [ ] All tests pass
- [ ] New tests added for new functionality
- [ ] Documentation updated (if needed)
- [ ] No merge conflicts with main branch
- [ ] Code follows project style guidelines
- [ ] Commit messages are clear and descriptive

### PR Template
```markdown
## Description
Brief description of the changes

## Related Issue
Fixes #(issue number)

## Type of Change
- [ ] Bug fix
- [ ] New feature
- [ ] Breaking change
- [ ] Documentation update

## Testing
Describe the tests you ran and how to reproduce them

## Screenshots (if applicable)

## Checklist
- [ ] Code builds successfully
- [ ] Tests pass
- [ ] Documentation updated
```

## Areas for Contribution

### High Priority
- GitHub Copilot SDK integration
- Vector database support for semantic search
- Advanced content filtering
- Performance optimizations
- Additional context sources (databases, APIs)

### Medium Priority
- Docker and Kubernetes support
- CI/CD pipeline improvements
- Additional unit tests
- Integration tests
- Performance benchmarks

### Low Priority
- UI/Admin panel
- Additional documentation
- Example implementations
- Code cleanup and refactoring

## Documentation

When updating documentation:
- Keep it clear and concise
- Include code examples where appropriate
- Update README.md for major features
- Add comments to complex code
- Update DEVELOPMENT.md for architectural changes

## Testing Standards

### Unit Tests
- Use xUnit
- Mock dependencies with Moq
- Use FluentAssertions for readable assertions
- Test both success and failure scenarios
- Test edge cases and boundary conditions

Example:
```csharp
[Theory]
[InlineData("")]
[InlineData(null)]
[InlineData("   ")]
public async Task ProcessMessage_WithInvalidInput_ThrowsArgumentException(string input)
{
    // Arrange
    var service = CreateService();

    // Act & Assert
    await Assert.ThrowsAsync<ArgumentException>(
        () => service.ProcessMessageAsync(input));
}
```

### Integration Tests
- Test complete workflows
- Use TestServer for API tests
- Clean up test data
- Use realistic test scenarios

## Code Review Process

1. **Automated Checks**: CI/CD pipeline runs automatically
2. **Peer Review**: At least one maintainer reviews the code
3. **Feedback**: Address review comments
4. **Approval**: Maintainer approves the PR
5. **Merge**: Code is merged into main branch

## Release Process

1. Version bump following [Semantic Versioning](https://semver.org/)
2. Update CHANGELOG.md
3. Create release tag
4. Build and publish NuGet packages (if applicable)
5. Deploy to production

## Getting Help

- **Issues**: Search existing issues or create a new one
- **Discussions**: Use GitHub Discussions for questions
- **Documentation**: Check README.md and DEVELOPMENT.md
- **Contact**: Reach out to maintainers

## Recognition

Contributors are recognized in:
- CONTRIBUTORS.md file
- Release notes
- Project documentation

## License

By contributing, you agree that your contributions will be licensed under the MIT License.

## Questions?

Don't hesitate to ask questions! We're here to help.

---

Thank you for contributing to ContextPilot-DotNet! 🎉
