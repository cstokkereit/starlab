namespace StarLab.Application.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// Represents a data provider for chart overlays.
    /// </summary>
    public interface IOverlayDataProvider
    {
        /// <summary>
        /// Gets the data for the specified overlay.
        /// </summary>
        /// <param name="name">The name of the overlay.</param>param>
        /// <returns>An <see cref="IOverlayData"/> that contains the overlay data.</returns>
        IOverlayData GetOverlayData(string name);
    }
}
