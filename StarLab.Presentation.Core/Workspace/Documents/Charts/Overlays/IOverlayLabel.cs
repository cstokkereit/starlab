namespace StarLab.Presentation.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// Represents a label in a chart overlay.
    /// </summary>
    public interface IOverlayLabel
    {
        /// <summary>
        /// Gets the label text.
        /// </summary>
        string Text { get; }

        /// <summary>
        /// Gets the x coordinate of the label.
        /// </summary>
        double X { get; }

        /// <summary>
        /// Gets the y coordinate of the label.
        /// </summary>
        double Y { get; }
    }
}
