using StarLab.Application.Workspace.Documents.Charts.Overlays;

namespace StarLab.Application.Workspace.Documents.Charts
{
    /// <summary>
    /// Used by a <see cref="UseCase{TOutputPort}"/> to update the document.
    /// </summary>
    public interface IChartOutputPort : IOutputPort
    {
        /// <summary>
        /// Adds an overlay to the chart.
        /// </summary>
        /// <param name="dto">An <see cref="OverlayDTO"/> that specifies the content of the overlay.</param>
        void AddOverlay(OverlayDTO dto);

        /// <summary>
        /// Applies the new chart settings to the preview.
        /// </summary>
        /// <param name="dto">A <see cref="ChartDTO"/> that specifies the state of the chart.</param>
        void ApplyChanges(ChartDTO dto);

        /// <summary>
        /// Removes an overlay from the chart.
        /// </summary>
        /// <param name="name">The name of the overlay.</param>
        void RemoveOverlay(string name);

        /// <summary>
        /// Plots the chart.
        /// </summary>
        /// <param name="stars">A <see cref="List{StarDTO}"> containing the chart data.</param>
        void PlotChart(List<StarDTO> stars);
    }
}
