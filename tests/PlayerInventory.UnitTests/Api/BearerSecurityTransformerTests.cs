using Microsoft.OpenApi;
using PlayerInventory.Api.OpenApi;

namespace PlayerInventory.UnitTests.Api;

public class BearerSecurityTransformerTests
{
    [Fact]
    public async Task Transform_AddsJwtBearerSchemeAndRequirement()
    {
        var document = new OpenApiDocument();

        await new BearerSecurityTransformer().TransformAsync(document, null!, CancellationToken.None);

        var scheme = document.Components!.SecuritySchemes!["Bearer"];
        Assert.Equal(SecuritySchemeType.Http, scheme.Type);
        Assert.Equal("bearer", scheme.Scheme);
        Assert.Equal("JWT", scheme.BearerFormat);

        var requirement = Assert.Single(document.Security!);
        Assert.Equal("Bearer", Assert.Single(requirement).Key.Reference.Id);
    }

    [Fact]
    public async Task Transform_KeepsExistingSchemes()
    {
        var document = new OpenApiDocument
        {
            Components = new OpenApiComponents
            {
                SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
                {
                    ["Other"] = new OpenApiSecurityScheme { Type = SecuritySchemeType.ApiKey }
                }
            }
        };

        await new BearerSecurityTransformer().TransformAsync(document, null!, CancellationToken.None);

        Assert.Contains("Other", document.Components.SecuritySchemes.Keys);
        Assert.Contains("Bearer", document.Components.SecuritySchemes.Keys);
    }
}
