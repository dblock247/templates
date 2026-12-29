using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Jetpack.WebApi.Security.OpenApi;

public class SchemaTransformer : IOpenApiSchemaTransformer
{
    public async Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
    {
    }
}
