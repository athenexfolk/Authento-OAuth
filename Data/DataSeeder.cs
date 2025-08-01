using Microsoft.AspNetCore.Identity;
using OpenIddict.Abstractions;

namespace Authento.Data;

public class DataSeeder(IServiceProvider serviceProvider) : IHostedService
{
    private readonly IServiceProvider _serviceProvider = serviceProvider;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);

        await PopulateClients(scope, cancellationToken);
        await PopulateUsers(scope, cancellationToken);
    }
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public async Task PopulateClients(IServiceScope scope, CancellationToken cancellationToken)
    {
        IOpenIddictApplicationManager applicationManager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();

        OpenIddictApplicationDescriptor postmanAuthCodeDescriptor = new()
        {
            ClientId = "postman_auth_code",
            DisplayName = "Postman Authorization Code",
            RedirectUris = { new Uri("https://oauth.pstmn.io/v1/callback") },
            Permissions =
            {
                OpenIddictConstants.Permissions.Endpoints.Authorization,
                OpenIddictConstants.Permissions.Endpoints.Token,

                OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,

                OpenIddictConstants.Permissions.ResponseTypes.Code,
            }
        };

        if (await applicationManager.FindByClientIdAsync(postmanAuthCodeDescriptor.ClientId, cancellationToken) is null)
        {
            await applicationManager.CreateAsync(postmanAuthCodeDescriptor, cancellationToken);
        }
    }

    public async Task PopulateUsers(IServiceScope scope, CancellationToken cancellationToken)
    {
        UserManager<IdentityUser> userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        IdentityUser user = new()
        {
            UserName = "testuser",
            Email = "test@email.com"
        };

        if (await userManager.FindByNameAsync(user.UserName) is null)
        {
            IdentityResult result = await userManager.CreateAsync(user, "Test@1234");
            if (!result.Succeeded)
            {
                throw new Exception($"Failed to create user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
    }
}
