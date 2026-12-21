namespace ei8.Cortex.Un8y.Port.Adapter.UI.Views
{
    public class DocumentActivationRequestedEventArgs(IObject @object) : EventArgs
    {
        public IObject Object { get; } = @object;
    }
}
