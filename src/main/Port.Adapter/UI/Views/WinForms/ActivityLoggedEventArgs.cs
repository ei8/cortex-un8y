namespace ei8.Cortex.Un8y.Port.Adapter.UI.Views
{
    public class ActivityLoggedEventArgs
    (
        IEnumerable<Guid?> presynapticIds,
        Guid neuronId,
        NeuronStatusValue newStatus
    )
        : EventArgs
    {
        public IEnumerable<Guid?> PresynapticIds { get; } = presynapticIds;
        public Guid NeuronId { get; } = neuronId;
        public NeuronStatusValue NewStatus { get; } = newStatus;
    }
}
