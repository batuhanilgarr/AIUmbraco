using Umbraco.Cms.Core.Manifest;
using System.Collections.Generic;

namespace AIUmbraco.Manifest;

public class AiSeoManifest : IManifestFilter
{
    public void Filter(List<Umbraco.Cms.Core.Manifest.PackageManifest> manifests)
    {
        var assembly = typeof(AiSeoManifest).Assembly;
        
        var manifest = new Umbraco.Cms.Core.Manifest.PackageManifest
        {
            PackageName = "AI SEO",
            PackageId = "AIUmbraco.AiSeo",
            Version = "1.0.0",
            AllowPackageTelemetry = true,
            PackageView = "/App_Plugins/AiSeo/package.html",
            BundleOptions = BundleOptions.None,
            Scripts = new[]
            {
                "/App_Plugins/AiSeo/backoffice/aiSeo/ai-seo.resource.js",
                "/App_Plugins/AiSeo/backoffice/aiSeo/ai-seo.service.js",
                "/App_Plugins/AiSeo/backoffice/aiSeo/ai-seo.controller.js"
            },
            Stylesheets = new[]
            {
                "/App_Plugins/AiSeo/backoffice/aiSeo/ai-seo.css"
            }
        };
        
        manifests.Add(manifest);
    }
}
