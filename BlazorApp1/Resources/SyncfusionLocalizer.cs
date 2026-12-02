using System.Resources;
using Syncfusion.Blazor;

namespace BlazorApp1.Resources;

public class SyncfusionLocalizer : ISyncfusionStringLocalizer
{
    public string GetText(string key) => ResourceManager.GetString(key) ?? string.Empty;

    public ResourceManager ResourceManager =>
        new("BlazorApp1.Resources.SyncfusionBlazorLocalization", typeof(SyncfusionLocalizer).Assembly);
}
