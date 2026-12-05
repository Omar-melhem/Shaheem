using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Shahm.Platform.Problems;

namespace Shahm.Platform.Hosting;

/// <summary>Publishes the stable error-code matrix in the OpenAPI document as <c>x-shahm-error-codes</c>.</summary>
internal sealed class OpenApiErrorMatrix : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken ct)
    {
        var matrix = new System.Text.Json.Nodes.JsonArray();
        foreach (var kind in ApiProblems.All)
            matrix.Add(new System.Text.Json.Nodes.JsonObject
            {
                ["code"] = kind.Code,
                ["status"] = kind.Status,
                ["type"] = kind.Type,
                ["title"] = kind.Title,
            });
        document.Info.Description = "SHAHM API. Errors use RFC 9457 application/problem+json with stable `code`, `type`, `title`, `status` and `traceId`; see x-shahm-error-codes.";
        document.Info.Extensions ??= new Dictionary<string, IOpenApiExtension>();
        document.Info.Extensions["x-shahm-error-codes"] = new JsonNodeExtension(matrix);
        return Task.CompletedTask;
    }
}

/// <summary>
/// Publishes each operation's own stable codes (from <see cref="ProblemCodesMetadata"/>) as
/// <c>x-shahm-error-codes</c> on the operation, so clients know exactly which codes a route returns.
/// </summary>
internal sealed class OpenApiOperationErrorCodes : IOpenApiOperationTransformer
{
    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken ct)
    {
        var metadata = context.Description.ActionDescriptor.EndpointMetadata.OfType<ProblemCodesMetadata>().LastOrDefault();
        if (metadata is null) return Task.CompletedTask;
        var codes = new System.Text.Json.Nodes.JsonArray();
        foreach (var kind in metadata.Kinds)
            codes.Add(new System.Text.Json.Nodes.JsonObject { ["code"] = kind.Code, ["status"] = kind.Status });
        operation.Extensions ??= new Dictionary<string, IOpenApiExtension>();
        operation.Extensions["x-shahm-error-codes"] = new JsonNodeExtension(codes);
        return Task.CompletedTask;
    }
}
