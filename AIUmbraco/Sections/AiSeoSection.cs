using Umbraco.Cms.Core.Sections;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using System.ComponentModel;
using Umbraco.Cms.Core;

namespace AIUmbraco.Sections;

public class AiSeoSection : ISection
{
    // Using a new unique alias
    public const string SectionAlias = "aiSeoSection";
    
    public string Alias => SectionAlias;
    
    public string Name => "AI SEO";
    
    // Add these properties to ensure proper display in the backoffice
    public string Icon => "icon-robot";
    
    public int SortOrder => 10;
}
