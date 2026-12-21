using Timer = System.Threading.Timer;

namespace ei8.Cortex.Un8y.Port.Adapter.UI.Views
{
    public interface IEmitter : IPhysical, ISectoral
    {
        public void Emit();

        event EventHandler<EmittedEventArgs> Emitted;
    }
}
