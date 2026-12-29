using System.Security.Claims;
using System.Text.Json;
using Duende.IdentityModel;
using Duende.IdentityServer;
using Duende.IdentityServer.Test;

namespace Jetpack.Idp;

public static class TestUsers
{
    public static List<TestUser> Users
    {
        get
        {
            var address = new
            {
                street_address = "One Hacker Way",
                locality = "Heidelberg",
                postal_code = "69118",
                country = "Germany"
            };

            return new List<TestUser>
            {
                new TestUser
                {
                    // SubjectId =
                    SubjectId = "1",
                    Username = "John",
                    Password = "password",
                    Claims =
                    {
                        new Claim("role", "PayingUser"),
                        new Claim(JwtClaimTypes.GivenName, "John"),
                        new Claim(JwtClaimTypes.FamilyName, "Doe"),
                        new Claim("country", "us"),
                    }
                },
                new TestUser
                {
                    // SubjectId = "83d17945-9f75-441e-a529-0fd3a14bf688",
                    SubjectId = "2",
                    Username = "Jane",
                    Password = "password",
                    Claims =
                    {
                        new Claim("role", "FreeUser"),
                        new Claim(JwtClaimTypes.GivenName, "Jane"),
                        new Claim(JwtClaimTypes.FamilyName, "Doe"),
                        new Claim("country", "be"),
                    }
                }
            };

            // return new List<TestUser>
            // {
            //
            //     new TestUser
            //     {
            //         SubjectId = "1",
            //         Username = "alice",
            //         Password = "alice",
            //         Claims =
            //         {
            //             new Claim(JwtClaimTypes.Name, "Alice Smith"),
            //             new Claim(JwtClaimTypes.GivenName, "Alice"),
            //             new Claim(JwtClaimTypes.FamilyName, "Smith"),
            //             new Claim(JwtClaimTypes.Email, "AliceSmith@example.com"),
            //             new Claim(JwtClaimTypes.EmailVerified, "true", ClaimValueTypes.Boolean),
            //             new Claim(JwtClaimTypes.WebSite, "http://alice.example.com"),
            //             new Claim(JwtClaimTypes.Address, JsonSerializer.Serialize(address), IdentityServerConstants.ClaimValueTypes.Json)
            //         }
            //     },
            //     new TestUser
            //     {
            //         SubjectId = "2",
            //         Username = "bob",
            //         Password = "bob",
            //         Claims =
            //         {
            //             new Claim(JwtClaimTypes.Name, "Bob Smith"),
            //             new Claim(JwtClaimTypes.GivenName, "Bob"),
            //             new Claim(JwtClaimTypes.FamilyName, "Smith"),
            //             new Claim(JwtClaimTypes.Email, "BobSmith@example.com"),
            //             new Claim(JwtClaimTypes.EmailVerified, "true", ClaimValueTypes.Boolean),
            //             new Claim(JwtClaimTypes.WebSite, "http://bob.example.com"),
            //             new Claim(JwtClaimTypes.Address, JsonSerializer.Serialize(address), IdentityServerConstants.ClaimValueTypes.Json)
            //         }
            //     }
            // };
        }
    }
}
