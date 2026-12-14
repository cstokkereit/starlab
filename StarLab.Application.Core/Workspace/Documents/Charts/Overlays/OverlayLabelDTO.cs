namespace StarLab.Application.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// A data transfer object that represents an overlay label.
    /// </summary>
    public class OverlayLabelDTO
    {
        public OverlayLabelDTO()
        {
            Text = string.Empty;
        }

        public string Text;

        public double X;

        public double Y;
    }
}
