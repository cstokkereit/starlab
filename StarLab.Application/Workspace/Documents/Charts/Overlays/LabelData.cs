using StarLab.Domain.Core;
using StarLab.Domain.Data;

namespace StarLab.Application.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// Provides the data required to create an overlay label.
    /// </summary>
    internal class LabelData : ILabelData
    {
        /// <summary>
        /// Initialises a new instance of the <see cref="LabelData"/> class.
        /// </summary>
        /// <param name="coordinates">The coordinates that specify the location of the label.</param>
        /// <param name="text">The label text.</param>
        public LabelData(IEnumerable<JsonCoordinate> coordinates, string text)
        {
            Point = CreatePoint(coordinates);
            
            Text = text;
        }

        /// <summary>
        /// Gets the point that specifies the location of the label.
        /// </summary>
        public IPointData Point { get; }

        /// <summary>
        /// Gets the label text.
        /// </summary>
        public string Text { get; }

        /// <summary>
        /// Creates the point that specifies the location of the label.
        /// </summary>
        /// <param name="coordinates">The coordinates that specify the location of the label.</param>
        /// <returns>An <see cref="IPointData"/> that specifies the location of the label.</returns>
        private IPointData CreatePoint(IEnumerable<JsonCoordinate> coordinates)
        {
            var point = new PointData();

            foreach (var coordinate in coordinates)
            {
                if (coordinate.Name == StellarParameters.SpectralClass && !string.IsNullOrEmpty(coordinate.Value))
                {
                    point.AddCoordinate(coordinate.Name, SpectralClasses.ToDouble(coordinate.Value));
                }
                else if (!string.IsNullOrEmpty(coordinate.Name) && double.TryParse(coordinate.Value, out var value))
                {
                    point.AddCoordinate(coordinate.Name, value);
                }
            }

            return point;
        }
    }
}
