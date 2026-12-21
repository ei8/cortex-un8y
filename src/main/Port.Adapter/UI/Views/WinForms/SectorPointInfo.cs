using System.Drawing.Drawing2D;

namespace ei8.Cortex.Un8y.Port.Adapter.UI.Views
{
    public class SectorPointInfo(ISector sector, GraphicsPath path, IEnumerable<Point> circumferencePoints)
    {
        public ISector Sector { get; init; } = sector;
        public GraphicsPath Path { get; init; } = path;
        public IEnumerable<Point> CircumferencePoints { get; init; } = circumferencePoints;
    }
}