using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Identity.Web;
using Microsoft.IdentityModel.Tokens;

namespace API.Extensions;

public static class IdentityServiceExtensions
{
    public static IServiceCollection AddIdentityServices(
        this IServiceCollection services,
        IConfiguration config)
    {
        var tokenKey = config["TokenKey"]
            ?? throw new InvalidOperationException("TokenKey not found");

        services
            .AddAuthentication(options =>
            {
                options.DefaultScheme = "Smart";
                options.DefaultAuthenticateScheme = "Smart";
                options.DefaultChallengeScheme = "Smart";
            })
            .AddPolicyScheme("Smart", "Local or Entra bearer", options =>
            {
                options.ForwardDefaultSelector = context =>
                {
                    var header = context.Request.Headers.Authorization.ToString();

                    if (!header.StartsWith(
                            "Bearer ",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        return "LocalJwt";
                    }

                    var token = header["Bearer ".Length..].Trim();

                    try
                    {
                        var issuer = new JwtSecurityTokenHandler()
                        .ReadJwtToken(token)
                        .Issuer ?? string.Empty;

                        var isEntraToken =
                            issuer.StartsWith(
                                "https://login.microsoftonline.com/",
                                StringComparison.OrdinalIgnoreCase) ||
                            issuer.StartsWith(
                                "https://sts.windows.net/",
                                StringComparison.OrdinalIgnoreCase);

                        return isEntraToken ? "EntraId" : "LocalJwt";
                    }
                    catch (ArgumentException)
                    {
                        return "LocalJwt";
                    }
                    catch (SecurityTokenException)
                    {
                        return "LocalJwt";
                    }
                };
            })
            .AddJwtBearer("LocalJwt", options =>
            {
                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(tokenKey)),
                        ValidateIssuer = false,
                        ValidateAudience = false
                    };
            })
            .AddMicrosoftIdentityWebApi(
                config.GetSection("AzureAd"),
                jwtBearerScheme: "EntraId");

        var eitherSchemePolicy = new AuthorizationPolicyBuilder(
                "LocalJwt",
                "EntraId")
            .RequireAuthenticatedUser()
            .Build();

        services.AddAuthorization(options =>
        {
            options.DefaultPolicy = eitherSchemePolicy;
            options.AddPolicy("AuthenticatedUser", eitherSchemePolicy);
        });

        return services;
    }
}