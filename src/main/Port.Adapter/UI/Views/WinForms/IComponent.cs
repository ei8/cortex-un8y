namespace ei8.Cortex.Un8y.Port.Adapter.UI.Views
{
    public interface IComponent : IObject
    {
        IComposite? Parent { get; set; }
    }
}
