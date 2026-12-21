namespace ei8.Cortex.Un8y.Port.Adapter.UI.Views
{
    public interface IComponentForm
    {
        object? Component { get; }
    }

    public interface IComponentForm<T> :
        IComponentForm
        where T : IComponent
    {
        T? TypedComponent { get; set; }
    }
}
