using System.ComponentModel;

namespace ei8.Cortex.Un8y.Port.Adapter.UI.Views
{
    public interface INamed : INotifyPropertyChanged
    {
        public string Name { get; set; }
    }
}
