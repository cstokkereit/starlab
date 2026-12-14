namespace StarLab.Application.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// Provides the data required to generate a chart overlay.
    /// </summary>
    public class OverlayData : IOverlayData
    {
        private readonly List<ILabelData> labels = new List<ILabelData>(); // A list containing the data required to create the labels that comprise the overlay.

        /// <summary>
        /// Gets the labels for the overlay.
        /// </summary>
        public IEnumerable<ILabelData> Labels => labels;

        /// <summary>
        /// Sets the data for the overlay.
        /// </summary>
        /// <param name="labels"></param>
        public void SetData(IEnumerable<ILabelData> labels)
        {
            this.labels.Clear();
            this.labels.AddRange(labels);
        }
    }
}
