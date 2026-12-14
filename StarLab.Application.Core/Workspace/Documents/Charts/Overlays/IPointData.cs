namespace StarLab.Application.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// Represents the data required to create a point in a chart overlay.
    /// </summary>
    public interface IPointData
    {
        /// <summary>
        /// Gets the value of the specified coordinate.
        /// </summary>
        /// <param name="name">The name of the coordinate.</param>
        /// <returns>The value of the required coordinate.</returns>
        double GetCoordinate(string name);
    }
}
