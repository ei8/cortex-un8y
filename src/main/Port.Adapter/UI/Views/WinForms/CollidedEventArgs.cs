namespace ei8.Cortex.Un8y.Port.Adapter.UI.Views
{
    public class CollidedEventArgs(CollisionInfo info) : EventArgs
    {
        public CollisionInfo Info { get; } = info;
    }
}
