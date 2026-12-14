using StarLab.Application.Workspace.Documents.Charts.Overlays;

namespace StarLab.Presentation.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// View model representation of a label that is part of a chart overlay.
    /// </summary>
    internal class OverlayLabel : IOverlayLabel
    {
        /// <summary>
        /// Initialises a new instance of the <see cref="OverlayLabel"/> class.
        /// </summary>
        /// <param name="dto">The data transfer object containing the label data.</param>
        public OverlayLabel(OverlayLabelDTO dto)
        {
            Text = dto.Text;

            X = dto.X;
            Y = dto.Y;
        }

        /// <summary>
        /// Gets the label text.
        /// </summary>
        public string Text { get; }

        /// <summary>
        /// Gets the x coordinate of the label.
        /// </summary>
        public double X { get; }

        /// <summary>
        /// Gets the y coordinate of the label.
        /// </summary>
        public double Y { get; }
    }
}
