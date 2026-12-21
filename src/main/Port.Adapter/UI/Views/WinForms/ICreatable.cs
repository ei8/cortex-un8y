namespace ei8.Cortex.Un8y.Port.Adapter.UI.Views
{
    public interface ICreatable : IPhysical, IComponent, INamed
    {
        void Initialize(string name, IComposite parent);
    }
}
