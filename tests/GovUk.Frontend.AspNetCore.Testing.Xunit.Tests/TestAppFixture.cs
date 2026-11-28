namespace GovUk.Frontend.AspNetCore.Testing.Xunit.Tests;

/// <summary>
/// <see cref="TestApp"/> as an xUnit fixture, started before the tests that use it and stopped after them.
/// </summary>
public sealed class TestAppFixture : TestApp, IAsyncLifetime;
