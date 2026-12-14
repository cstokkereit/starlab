namespace StarLab.Application.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// Represents the data required to generate an overlay.
    /// </summary>
    public interface IOverlayData
    {
        /// <summary>
        /// Gets the label data for the overlay.
        /// </summary>
        IEnumerable<ILabelData> Labels { get; }
    }
}
