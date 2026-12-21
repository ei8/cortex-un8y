namespace ei8.Cortex.Un8y.Port.Adapter.UI.Views
{
    public interface ILocated : IPhysical, IComponent
    {
        public Point Location { get; set; }
    }
}
