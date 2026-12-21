namespace ei8.Cortex.Un8y.Port.Adapter.UI.Views
{
    public class CollisionInfo(IComponent receiver, IComponent cause, int count)
    {
        public IComponent Receiver { get; init; } = receiver;
        public IComponent Cause { get; init; } = cause;
        public int Count { get; init; } = count;
    }
}
