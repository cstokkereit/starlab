namespace StarLab.Presentation.Workspace.Documents.Charts
{
    /// <summary>
    /// Represents a custom tick label.
    /// </summary>
    public interface ITickLabel
    {
        /// <summary>
        /// Gets the tick label position.
        /// </summary>
        double Position { get; }

        /// <summary>
        /// Gets the tick label text.
        /// </summary>
        string Text { get; }
    }
}
