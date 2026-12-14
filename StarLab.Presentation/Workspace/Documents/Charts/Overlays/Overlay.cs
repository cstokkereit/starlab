using StarLab.Application.Workspace.Documents.Charts.Overlays;

namespace StarLab.Presentation.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// View model representation of a chart overlay.
    /// </summary>
    internal class Overlay : ChartElement, IOverlay
    {
        /// <summary>
        /// Initialises a new instance of the <see cref="Overlay"> class.
        /// </summary>
        /// <param name="dto">A data transfer object that specifies the initial state of the overlay.</param>
        public Overlay(OverlayDTO dto)
            : base(dto.Colour, dto.Visible)
        {
            Labels = CreateLabels(dto.Labels);

            Font = new Font(dto.Font);

            Name = dto.Name;
        }

        /// <summary>
        /// Gets the overlay font.
        /// </summary>
        public IFont Font { get; }

        /// <summary>
        /// Gets the overlay labels.
        /// </summary>
        public IEnumerable<IOverlayLabel> Labels { get; }

        /// <summary>
        /// Gets the overlay name.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Creates the overlay labels from the specified data transfer objects.
        /// </summary>
        /// <param name="dtos">An <see cref="IEnumerable{OverlayLabelDTO}"/> containing the data required to create the labels.</param>
        /// <returns></returns>
        private IEnumerable<IOverlayLabel> CreateLabels(IEnumerable<OverlayLabelDTO> dtos)
        {
            List<IOverlayLabel> labels = new List<IOverlayLabel>();

            foreach (var dto in dtos)
            {
                labels.Add(new OverlayLabel(dto));
            }

            return labels;
        }
    }
}
