namespace StarLab.Presentation.Workspace.Documents.Charts
{
    /// <summary>
    /// View model representation of a custom tick label.
    /// </summary>
    public class TickLabel : ITickLabel
    {
        /// <summary>
        /// Initialises a new instance of the <see cref="TickLabel"> class.
        /// </summary>
        /// <param name="position">The tick label position.</param>
        /// <param name="text">The tick label text.</param>
        public TickLabel(double position, string text)
        {
            Position = position;
            Text = text;
        }

        /// <summary>
        /// Gets the tick label position.
        /// </summary>
        public double Position { get; }

        /// <summary>
        /// Gets the tick label text.
        /// </summary>
        public string Text { get; }
    }
}
