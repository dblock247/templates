using Jetpack.Application.Extensions;
using Jetpack.WebApi.Extensions;
using Jetpack.WebApi.Security.Policies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Scalar.AspNetCore;

namespace Jetpack.WebApi.Security.OpenApi;

public class OperationTransformer : IOpenApiOperationTransformer
{
    public async Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken)
    {
        var attributes = context.Description.ActionDescriptor.EndpointMetadata;
        if (attributes.Count == 0) return;

        var allowAnonymous = attributes.OfType<AllowAnonymousAttribute>().Any();
        if (allowAnonymous) return;

        var authorizeAttributes = attributes.OfType<AuthorizeAttribute>().ToList();
        if (authorizeAttributes.Count == 0) return;

        var scopes = GetScopes(authorizeAttributes);
        operation.Security ??= [];
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            { new OpenApiSecuritySchemeReference("bearer"), scopes }
        });

        var lineBreak = operation.Description.IsEmpty ? string.Empty : Environment.NewLine;
        operation.Description += $"{lineBreak}Applicable Policies: {string.Join(", ", scopes)}";

        foreach (var scope in scopes)
        {
            var badge = new BadgeAttribute(scope, BadgePosition.Before, "#FAA0A0");
            var existing = context.Description.ActionDescriptor.EndpointMetadata.OfType<BadgeAttribute>()
                .Any(x => x.Equals(badge));

            if (existing) continue;
            context.Description.ActionDescriptor.EndpointMetadata.Add(badge);
        }

        operation.Parameters ??= [];
        if (context.Description.IsMatch(RouteDefinitions.ClientProtectedRoutes))
        {
            operation.Parameters?.Add(new OpenApiParameter
            {
                Name = "ClientId",
                Description = "Testing",
                In = ParameterLocation.Header,
                Schema = new OpenApiSchema { Type = JsonSchemaType.String },
                Required = true,
            });

            operation.Parameters?.Add(new OpenApiParameter
            {
                Name = "ClientSecret",
                Description = "Clent secret key",
                In = ParameterLocation.Header,
                Schema = new OpenApiSchema { Type = JsonSchemaType.String },
                Required = true,
            });
        }

        operation.Parameters?.Add(new OpenApiParameter
        {
            Name = "UserName",
            Description = "Username of the caller",
            In = ParameterLocation.Header,
            Schema = new OpenApiSchema { Type = JsonSchemaType.String },
            Required = true,
        });
    }

    protected virtual List<string> GetScopes(IEnumerable<AuthorizeAttribute> attributes)
        => attributes
            .Where(x => x.Policy != null)
            .Select(x => x.Policy ?? "N/A")
            .Distinct()
            .ToList();
}
