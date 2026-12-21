using System.Collections.Specialized;

namespace ei8.Cortex.Un8y.Port.Adapter.UI.Views
{
    public interface IComposite : IComponent
    {
        void Add(IComponent component);

        void Remove(IComponent component);

        IEnumerable<IComponent> Components { get; }

        event NotifyCollectionChangedEventHandler? NotifyCollectionChanged;
    }
}
