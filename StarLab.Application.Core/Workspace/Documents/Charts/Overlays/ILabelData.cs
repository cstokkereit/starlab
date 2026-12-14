namespace StarLab.Application.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// Represents the data required to create an overlay label.
    /// </summary>
    public interface ILabelData
    {
        /// <summary>
        /// Gets the point that specifies the location of the label.
        /// </summary>
        IPointData Point { get; }

        /// <summary>
        /// Gets the label text.
        /// </summary>
        string Text { get; }
    }
}
