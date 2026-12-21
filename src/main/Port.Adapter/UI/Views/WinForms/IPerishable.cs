namespace ei8.Cortex.Un8y.Port.Adapter.UI.Views
{
    public interface IPerishable : IPhysical, IComponent
    {
        public int Life { get; set; }
    }
}
