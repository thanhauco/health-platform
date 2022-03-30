using IdentityServer4.Models;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new List<IdentityResource>
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new List<ApiScope>
        {
            new ApiScope("patients", "Patients API"),
            new ApiScope("appointments", "Appointments API"),
        };

    public static IEnumerable<Client> Clients =>
        new List<Client>
        {
            new Client
            {
                ClientId = "healthportal",
                AllowedGrantTypes = GrantTypes.Code,
                RequirePkce = true,
                RequireClientSecret = false,
                RedirectUris = { "http://localhost:5003/authentication/login-callback" },
                PostLogoutRedirectUris = { "http://localhost:5003/authentication/logout-callback" },
                AllowedScopes = { "openid", "profile", "patients", "appointments" }
            }
        };
}