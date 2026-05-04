using System.Security.Claims;
using BankingSystem.Api.Controllers;
using BankingSystem.Api.Data;
using BankingSystem.Api.Models;
using BankingSystem.Api.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BankingSystem.Api.Tests;

public class AuthControllerTests
{
    [Fact]
    public async Task Login_InvalidPassword_ReturnsViewWithErrorMessage()
    {
        var options = new DbContextOptionsBuilder<BankingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var dbContext = new BankingDbContext(options);

        var user = new AppUser
        {
            Email = "operator@test.local",
            FirstName = "Aster",
            LastName = "Bekele"
        };

        var hasher = new PasswordHasher<AppUser>();
        user.PasswordHash = hasher.HashPassword(user, "Password123!");

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        var controller = new AuthController(dbContext);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };

        var result = await controller.Login(new LoginViewModel
        {
            Email = user.Email,
            Password = "WrongPassword123!"
        }, CancellationToken.None);

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<LoginViewModel>(view.Model);

        Assert.Equal("Invalid email or password.", model.ErrorMessage);
    }

    [Fact]
    public async Task Login_ValidCredentials_SignsInAndRedirectsHome()
    {
        var options = new DbContextOptionsBuilder<BankingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var dbContext = new BankingDbContext(options);

        var user = new AppUser
        {
            Email = "operator@test.local",
            FirstName = "Aster",
            LastName = "Bekele"
        };

        var hasher = new PasswordHasher<AppUser>();
        user.PasswordHash = hasher.HashPassword(user, "Password123!");

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        var authService = new RecordingAuthenticationService();
        var services = new ServiceCollection()
            .AddSingleton<IAuthenticationService>(authService)
            .BuildServiceProvider();

        var controller = new AuthController(dbContext);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                RequestServices = services,
                User = new ClaimsPrincipal(new ClaimsIdentity())
            }
        };

        var result = await controller.Login(new LoginViewModel
        {
            Email = user.Email,
            Password = "Password123!"
        }, CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Home", redirect.ControllerName);
        Assert.True(authService.SignInCalled);
        Assert.Equal(user.Email, authService.Principal?.FindFirstValue(ClaimTypes.Email));
        Assert.Equal($"{user.FirstName} {user.LastName}", authService.Principal?.Identity?.Name);
    }

    [Fact]
    public async Task Logout_SignsOutAndRedirectsToLogin()
    {
        var options = new DbContextOptionsBuilder<BankingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var dbContext = new BankingDbContext(options);

        var authService = new RecordingAuthenticationService();
        var services = new ServiceCollection()
            .AddSingleton<IAuthenticationService>(authService)
            .BuildServiceProvider();

        var controller = new AuthController(dbContext);
        ControllerTestHelpers.SetAuthenticatedUser(controller, Guid.NewGuid(), services: services);

        var result = await controller.Logout();

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Login", redirect.ActionName);
        Assert.True(authService.SignOutCalled);
    }

    private sealed class RecordingAuthenticationService : IAuthenticationService
    {
        public ClaimsPrincipal? Principal { get; private set; }

        public bool SignInCalled { get; private set; }

        public bool SignOutCalled { get; private set; }

        public Task<AuthenticateResult> AuthenticateAsync(HttpContext context, string? scheme)
            => Task.FromResult(AuthenticateResult.NoResult());

        public Task ChallengeAsync(HttpContext context, string? scheme, AuthenticationProperties? properties)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }

        public Task ForbidAsync(HttpContext context, string? scheme, AuthenticationProperties? properties)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }

        public Task SignInAsync(HttpContext context, string? scheme, ClaimsPrincipal principal, AuthenticationProperties? properties)
        {
            SignInCalled = true;
            Principal = principal;
            return Task.CompletedTask;
        }

        public Task SignOutAsync(HttpContext context, string? scheme, AuthenticationProperties? properties)
        {
            SignOutCalled = true;
            return Task.CompletedTask;
        }
    }
}
