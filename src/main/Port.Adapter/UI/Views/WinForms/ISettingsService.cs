using ei8.Cortex.Coding.Mirrors;

namespace ei8.Cortex.Un8y.Port.Adapter.UI.Views
{
    public interface ISettingsService
    {
        IEnumerable<MirrorConfig> Mirrors { get; set; }
    }
}
