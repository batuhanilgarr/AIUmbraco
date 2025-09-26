using AIUmbraco.Controllers;
using AIUmbraco.Dashboards;
using AIUmbraco.Manifest;
using AIUmbraco.Sections;
using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Web.Website.Controllers;

namespace AIUmbraco.Composers;

public class AiSeoComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        // Register services
        builder.Services.AddSingleton<Services.IAiSeoService, Services.AiSeoService>();
        
        // Add section - Umbraco will handle duplicates
        builder.Sections().Append<AiSeoSection>();
        
        // Add dashboard to the section
        builder.Dashboards()
            .Add<AiSeoDashboard>();
        
        // Register manifest
        builder.ManifestFilters().Append<AiSeoManifest>();
        
        // Register API controllers
        builder.Services.AddControllers().AddApplicationPart(typeof(AiSeoController).Assembly);
        
        // Add server variables if needed
        builder.AddNotificationHandler<ServerVariablesParsingNotification, ServerVariablesParsingHandler>();
        
        // In Umbraco 13, sections are automatically registered when using builder.Sections().Append()
        // No additional configuration should be needed for basic section registration
    }
}

// Handler to add server variables if needed
public class ServerVariablesParsingHandler : INotificationHandler<ServerVariablesParsingNotification>
{
    public void Handle(ServerVariablesParsingNotification notification)
    {
        if (notification.ServerVariables.ContainsKey("umbracoSettings"))
        {
            var umbracoSettings = notification.ServerVariables["umbracoSettings"] as Dictionary<string, object>;
            if (umbracoSettings != null)
            {
                umbracoSettings["aiSeo"] = new
                {
                    pluginPath = "/App_Plugins/AiSeo/"
                };
            }
        }
    }
}
