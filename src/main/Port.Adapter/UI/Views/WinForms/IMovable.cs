namespace ei8.Cortex.Un8y.Port.Adapter.UI.Views
{
    internal interface IMovable : ILocated
    {
        event EventHandler<CollidedEventArgs> Collided;

        event EventHandler<MovingEventArgs> Moving;

        void Collide(CollisionInfo info);

        void OnMoving(MovingEventArgs e);

        float Direction { get; set; }

        int Speed { get; set; }
    }
}
