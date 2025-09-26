using AIUmbraco.Sections;
using Umbraco.Cms.Core.Dashboards;
using Umbraco.Cms.Core.Models.ContentEditing;
using Umbraco.Cms.Core.Sections;

namespace AIUmbraco.Dashboards;

public class AiSeoDashboard : IDashboard
{
    public string Alias => "aiSeoDashboard";
    public string View => @"<div class=""umb-dashboard"">
        <div class=""umb-dashboard-content"">
            <h1>AI SEO Dashboard</h1>
            <p>This is a test dashboard. If you can see this, the dashboard is working.</p>
            <div id=""ai-seo-dashboard"" ng-controller=""AiSeo.DashboardController as vm"">
                <div class=""umb-box"">
                    <div class=""umb-box-header"">
                        <div class=""umb-box-header-title"">
                            AI SEO Settings
                        </div>
                    </div>
                    <div class=""umb-box-content"">
                        <p>Dashboard content will be loaded here.</p>
                    </div>
                </div>
            </div>
        </div>
    </div>";
    
    public string[] Sections => new[] { AiSeoSection.SectionAlias };
    public IAccessRule[] AccessRules => Array.Empty<IAccessRule>();
    
    // Required properties for Umbraco 13
    public string ViewPath => "/App_Plugins/AiSeo/backoffice/aiSeo/ai-seo.dashboard.html";
    public string Icon => "icon-robot";
    public string Name => "AI SEO Dashboard";
    public string ViewModel => null;
    public bool ShowInSettingsView => true;
    public string[] TabViewModels => Array.Empty<string>();
    public string[] Tabs => Array.Empty<string>();
}
