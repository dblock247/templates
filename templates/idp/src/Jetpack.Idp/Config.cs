using Duende.IdentityServer;
using Duende.IdentityServer.Models;

namespace Jetpack.Idp;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
    [
        new IdentityResources.OpenId(),
        new IdentityResources.Profile(),
        new IdentityResource("roles", "Your roles(s)", ["role"]),
        new IdentityResource("country", "The country you're living in", ["country"])
    ];

    public static IEnumerable<ApiResource> ApiResources =>
    [
        new ApiResource("jetpack.technologies", "Jetpack Technologies", ["role", "country"])
        {
            Scopes = [
                "jetpack.technologies.fullaccess",
                "jetpack.technologies.read",
                "jetpack.technologies.write"
            ]
        }
    ];

    public static IEnumerable<ApiScope> ApiScopes =>
    [
        new ApiScope("jetpack.technologies.fullaccess"),
        new ApiScope("jetpack.technologies.read"),
        new ApiScope("jetpack.technologies.write"),
    ];

    public static IEnumerable<Client> Clients =>
    [
        new Client
        {
            ClientId = "jetpack.technologies",
            ClientName = "Jetpack Technologies",
            AllowedGrantTypes = GrantTypes.Code,
            RedirectUris =
            {
                "https://localhost:7259/signin-oidc",
                "https://localhost/signin-oidc",
            },
            PostLogoutRedirectUris =
            {
                "https://localhost:7259/signout-callback-oidc",
            },
            AllowedScopes =
            {
                IdentityServerConstants.StandardScopes.OpenId,
                IdentityServerConstants.StandardScopes.Profile,
                "roles",
                // "jetpack.technologies.fullaccess"
                "jetpack.technologies.read"
            },
            ClientSecrets =
            {
                new Secret("Secret".Sha256())
            },
            RequireConsent = true
        },
        new Client
        {
            ClientId = "scalar.dev.client",
            ClientName = "Jetpack Technologies",
            AllowedGrantTypes = GrantTypes.CodeAndClientCredentials,
            RequirePkce = true,
            RequireClientSecret = true,

            AccessTokenType = AccessTokenType.Jwt,
            AllowOfflineAccess = true,
            UpdateAccessTokenClaimsOnRefresh = true,
            AccessTokenLifetime = 120,
            // AuthorizationCodeLifetime = 300,
            // IdentityTokenLifetime = 300,
            AllowedCorsOrigins = { "https://localhost:7256" },
            RedirectUris =
            {
                "https://localhost:7256/signin-oidc",
                "https://localhost/signin-oidc",
                "https://localhost:7256/scalar/v1.0"
            },
            // PostLogoutRedirectUris =
            // {
            //     "https://localhost:7259/signout-callback-oidc",
            // },
            AllowedScopes =
            {
                IdentityServerConstants.StandardScopes.OpenId,
                IdentityServerConstants.StandardScopes.Profile,
                "roles",
                "jetpack.technologies.fullaccess",
                "country"
            },
            ClientSecrets =
            {
                new Secret("Secret".Sha256())
            },
            // RequireConsent = true,
            AllowAccessTokensViaBrowser = true
        },
        new Client
        {
            ClientId = "bff.backend",
            ClientName = "Bff Backend",
            AllowedGrantTypes = GrantTypes.CodeAndClientCredentials,
            AccessTokenType = AccessTokenType.Jwt,
            AllowOfflineAccess = true,
            UpdateAccessTokenClaimsOnRefresh = true,
            AccessTokenLifetime = 120,
            // AuthorizationCodeLifetime = 300,
            // IdentityTokenLifetime = 300,
            RedirectUris =
            {
                "https://localhost:7138/signin-oidc",
                "https://localhost:4200/signin-oidc",
                "https://localhost:7256/signin-oidc",
                "https://localhost/signin-oidc"
            },
            PostLogoutRedirectUris =
            {
                "https://localhost:7138/signout-callback-oidc",
                "https://localhost:4200/signout-callback-oidc",
            },
            AllowedScopes =
            {
                IdentityServerConstants.StandardScopes.OpenId,
                IdentityServerConstants.StandardScopes.Profile,
                "roles",
                // "jetpack.technologies.fullaccess",
                "jetpack.technologies.read",
                "jetpack.technologies.write",
                "country"
            },
            ClientSecrets =
            {
                new Secret("Secret".Sha256())
            },
            // RequireConsent = true,
            AllowAccessTokensViaBrowser = true
        },
    ];
}
