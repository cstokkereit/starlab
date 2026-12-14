namespace StarLab.Application.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// Provides the data required to create a point in a chart overlay.
    /// </summary>
    internal class PointData : IPointData
    {
        private readonly Dictionary<string, double> coordinates = new Dictionary<string, double>(); // A dictionary containing the coordinates that can be used to specify the location of the point.

        /// <summary>
        /// Adds the value of the specified coordinate to the point.
        /// </summary>
        /// <param name="name">The name of the coordinate.</param>
        /// <param name="value">The value of the coordinate.</param>
        public void AddCoordinate(string name, double value)
        {
            coordinates.Add(name, value);
        }

        /// <summary>
        /// Gets the value of the specified coordinate.
        /// </summary>
        /// <param name="name">The name of the coordinate.</param>
        /// <returns>The value of the required coordinate.</returns>
        public double GetCoordinate(string name)
        {
            if (coordinates.TryGetValue(name, out double value))
            {
                return value;
            }

            throw new KeyNotFoundException($"Coordinate '{name}' not found.");
        }
    }
}
