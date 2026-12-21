namespace ei8.Cortex.Un8y.Port.Adapter.UI.Views
{
    public class EmittedEventArgs : EventArgs 
    {
        public EmittedEventArgs(IEnumerable<IComponent> emission)
        {
            ArgumentNullException.ThrowIfNull(emission);

            this.Emission = emission;
        }

        public IEnumerable<IComponent> Emission { get; }
    }
}
