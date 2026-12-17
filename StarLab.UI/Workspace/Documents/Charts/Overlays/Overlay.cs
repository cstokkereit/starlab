using ScottPlot;
using ScottPlot.Plottables;
using StarLab.Presentation.Workspace.Documents.Charts.Overlays;
using StarLab.Serialisation.Workspace.Documents.Charts;

namespace StarLab.UI.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// Plots the elements that comrise an overlay on the chart.
    /// </summary>
    internal class Overlay : IDisposable
    {
        private readonly List<IPlottable> plottables = new List<IPlottable>(); // A list containing the plottable elements.

        private readonly Plot plot; // The plot that displays the overlay.

        private bool visible; // A flag that indicates whether the overlay is visable.

        private ScottPlot.Color colour; // The overlay colour.

        private Font font; // The overlay font.

        /// <summary>
        /// Initialises a new instance of the <see cref="Overlay"> class.
        /// </summary>
        /// <param name="plot">The <see cref="Plot"/> that displays the overlay.</param>
        /// 
        public Overlay(Plot plot, IOverlay overlay)
        {
            ArgumentNullException.ThrowIfNull(overlay, nameof(overlay));

            this.plot = plot ?? throw new ArgumentNullException(nameof(plot));

            colour = ScottPlot.Color.FromColor(System.Drawing.Color.FromName(overlay.Colour));

            font = new Font(overlay.Font.Family, overlay.Font.Size);

            visible = overlay.Visible;

            CreateLabels(overlay.Labels);

            Name = overlay.Name;
        }

        /// <summary>
        /// Gets or sets the overlay colour.
        /// </summary>
        public ScottPlot.Color Colour
        {
            get => colour;

            set
            {
                colour = value;
                UpdateElements();
            }
        }

        /// <summary>
        /// Gets or sets the overlay font.
        /// </summary>
        public Font Font
        {
            get => font;

            set
            {
                font = value;
                UpdateElements();
            }
        }

        /// <summary>
        /// Gets the overlay name.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets or sets a flag indicating that the overlay is visible.
        /// </summary>
        public bool Visible
        {
            get => visible;

            set
            {
                visible = value;
                UpdateElements();
            }
        }

        /// <summary>
        /// Releases all resources used by the <see cref="Overlay"/> object.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);

            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Refreshes the chart overlay.
        /// </summary>
        public void Refresh()
        {
            if (visible)
            {
                foreach (var plottable in plottables)
                {
                    plot.Add.Plottable(plottable);
                }
            }
            else
            {
                foreach (var plottable in plottables)
                {
                    plot.Remove(plottable);
                }
            }
        }

        /// <summary>
        /// Releases any resources used by the <see cref="Overlay"/> object.
        /// </summary>
        /// <param name="disposing">true if managed resources can be disposed of; <c>false</c>.</param>
        protected void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (var plottable in plottables)
                {
                    plot.Remove(plottable);
                }

                plottables.Clear();
            }
        }

        /// <summary>
        /// Creates the label elements and adds them to the list of plottable elements.
        /// </summary>
        /// <param name="labels">An <see cref="IEnumerable{IOverlayLabel}"/> that defines the location and format of the labels.</param>
        private void CreateLabels(IEnumerable<IOverlayLabel> labels)
        {
            var coordinates = new List<Coordinates>();

            foreach (var label in labels)
            {
                var coords = new Coordinates(label.X, label.Y);

                coordinates.Add(coords);

                var text = plot.Add.Text(label.Text, coords);

                text.LabelFontColor = colour;
                text.LabelFontName = font.Name;
                text.LabelFontSize = font.Size;
                text.LabelStyle.AntiAliasText = true;
                text.LabelStyle.SubpixelText = true;

                plottables.Add(text);
            }

            var points = plot.Add.ScatterPoints(coordinates, colour);
            points.MarkerShape = MarkerShape.FilledCircle; // TODO Point size and shape should be configurable
            points.MarkerSize = 3;
            
            plottables.Add(points);
        }

        /// <summary>
        /// Updates the elements that compose the overlay.
        /// </summary>
        private void UpdateElements()
        {
            foreach (var plottable in plottables)
            {
                if (plottable is Text text)
                {
                    text.LabelFontName = Font.FontFamily.Name;
                    text.LabelFontSize = Font.Size;
                    text.LabelFontColor = Colour;
                    text.IsVisible = Visible;
                }
                else if (plottable is Scatter points)
                {
                    //points.MarkerShape = MarkerShape.FilledCircle; // TODO Point size and shape 
                    //points.MarkerSize = 3;

                    points.IsVisible = Visible;
                    points.Color = Colour;
                }
            }
        }
    }
}
