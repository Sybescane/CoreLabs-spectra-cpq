using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.Documents.Api;

public static class DocumentsApiExtensions
{
    public static IMvcBuilder AddDocumentsControllers(this IMvcBuilder mvcBuilder)
    {
        mvcBuilder.AddApplicationPart(typeof(DocumentsApiAssemblyMarker).Assembly);
        return mvcBuilder;
    }
}
