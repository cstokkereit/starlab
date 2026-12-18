using log4net;
using ScottPlot;
using ScottPlot.Plottables;
using StarLab.Presentation;
using StarLab.Presentation.Workspace.Documents;
using StarLab.Presentation.Workspace.Documents.Charts;
using StarLab.Presentation.Workspace.Documents.Charts.Overlays;
using StarLab.Shared;
using StarLab.UI.Workspace.Documents.Charts.Overlays;

namespace StarLab.UI.Workspace.Documents.Charts
{
    // https://scottplot.net/cookbook/5.0/
    // https://astronomy.stackexchange.com/questions/39610/is-there-a-formula-for-absolute-magnitude-that-does-not-contain-an-apparent-magn
    // https://github.com/casaluca/bolometric-corrections

    /// <summary>
    /// A <see cref="UserControl"/> that implements the <see cref="IChartView"/> interface used to control the behaviour that is specific to a chart document.
    /// </summary>
    public partial class ChartView : ChildView, IChartView
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ChartView)); // The logger that will be used for writing log messages.

        private const int TITLE_PADDING = 7;

        private readonly Dictionary<string, Overlay> overlays = new Dictionary<string, Overlay>(); // A dictionary containing the chart overlays indexed by name.

        private readonly ScottPlot.Plottables.Rectangle selector; //

        private IChartViewPresenter? presenter; // The presenter that controls the view.

        private Scatter? points; // The scatter plot used to generate the colour magnitude diagram.

        private IChart? config; // The current chart configuration.

        /// <summary>
        /// Initialises a new instance of the <see cref="ChartView"> class.
        /// </summary>
        public ChartView()
            : base(ViewIDs.Chart, SplitViewPanels.Panel2)
        {
            InitializeComponent();

            Name = ViewNames.Chart;

            selector = chart.Plot.Add.Rectangle(0, 0, 0, 0);

            // add events to trigger in response to mouse actions
            chart.MouseMove += OnMouseMove;
            chart.MouseDown += OnMouseDown;
            chart.MouseUp += OnMouseUp;
        }

        /// <summary>
        /// Adds the specified overlay to the chart.
        /// </summary>
        /// <param name="config">The overlay configuration.</param>
        public void AddOverlay(IOverlay config)
        {
            overlays.TryAdd(config.Name, new Overlay(chart.Plot, config));
        }

        /// <summary>
        /// Attaches the <see cref="IChildViewPresenter"/> that controls the view.
        /// </summary>
        /// <param name="presenter">The <see cref="IChildViewPresenter"/> that controls the view.</param>
        public override void Attach(IChildViewPresenter presenter)
        {
            if (this.presenter != null) throw new InvalidOperationException(ExceptionMessages.PresenterAlreadyAttached);

            this.presenter = (IChartViewPresenter)presenter;

            log.Debug(LogEntries.PresenterAttached(presenter.GetType()));
        }

        /// <summary>
        /// Detaches the presenter that controls the view.
        /// </summary>
        public override void Detach()
        {
            if (presenter != null)
            {
                var type = presenter.GetType();

                presenter = null;

                log.Debug(LogEntries.PresenterDetached(type));
            }
        }

        /// <summary>
        /// Initialises the view.
        /// </summary>
        public override void Initialise()
        {
            selector.FillStyle.Color = Colors.Red.WithAlpha(0.2);
        }

        /// <summary>
        /// Plots the chart.
        /// </summary>
        /// <param name="config">The chart configuration.</param>
        /// <param name="data">The chart data.</param>
        public void PlotChart(IChart config, IChartData data)
        {
            points = chart.Plot.Add.ScatterPoints(data.GetSeries(config.X1.Data), data.GetSeries(config.Y1.Data));

            ConfigurePoints(config.PlotArea.Points);

            foreach (var overlay in overlays.Values)
            {
                overlay.Refresh();
            }

            chart.Refresh();
        }

        /// <summary>
        /// Removes the specified overlay from the chart.
        /// </summary>
        /// <param name="name">The overlay name.</param>
        public void RemoveOverlay(string name)
        {
            if (overlays.TryGetValue(name, out Overlay? overlay))
            {
                overlays.Remove(name);
                overlay.Dispose();
            }
        }

        /// <summary>
        /// Updates the chart following a change to the chart configuration.
        /// </summary>
        /// <param name="config">The new chart configuration.</param>
        public void UpdateChart(IChart config)
        {
            var limits = GetAxisLimits(config);

            ConfigureChart(config);

            foreach (var overlay in overlays.Values)
            {
                overlay.Refresh();
            }

            chart.Plot.Axes.SetLimits(limits);

            chart.Refresh();
        }

        /// <summary>
        /// Configures the chart axes.
        /// </summary>
        /// <param name="plot">The plot displayed in the chart control.</param>
        /// <param name="config">The chart configuration.</param>
        private void ConfigureAxes(Plot plot, IChart config)
        {
            plot.Axes.Rules.Clear();

            plot.Axes.Rules.Add(new LockAxisRule(Axis.Bottom, config.X1.Scale.Minimum, config.X1.Scale.Maximum));
            plot.Axes.Rules.Add(new LockAxisRule(Axis.Left, config.Y1.Scale.Minimum, config.Y1.Scale.Maximum));

            ConfigureAxis(plot.Axes.Bottom, config.X1);
            ConfigureAxis(plot.Axes.Right, config.Y2);
            ConfigureAxis(plot.Axes.Left, config.Y1);
            ConfigureAxis(plot.Axes.Top, config.X2);
        }

        /// <summary>
        /// Configures a chart axis.
        /// </summary>
        /// <param name="axis">The axis being configured.</param>
        /// <param name="config">The axis configuration.</param>
        private void ConfigureAxis(ScottPlot.IAxis axis, Presentation.Workspace.Documents.Charts.IAxis config)
        {
            axis.FrameLineStyle.Color = GetColour(config.Colour);

            if (axis == chart.Plot.Axes.Top)
            {
                ConfigureLabel(chart.Plot.Axes.Title.Label, config.Label);
            }
            else
            {
                ConfigureLabel(axis.Label, config.Label);
            }
            
            ConfigureScale(axis, config.Scale);
            
            axis.IsVisible = config.Visible;
        }

        /// <summary>
        /// Configures a chart.
        /// </summary>
        /// <param name="config">The chart configuration.</param>
        private void ConfigureChart(IChart config)
        {
            var plot = chart.Plot;

            plot.FigureBackground.Color = GetColour(config.BackColour);

            ConfigureTitle(config);

            ConfigureAxes(plot, config);

            ConfigurePlotArea(plot, config.PlotArea);

            ConfigureOverlays(config.Overlays);

            this.config = config;
        }

        /// <summary>
        /// Configures a label.
        /// </summary>
        /// <param name="label">The label being configured.</param>
        /// <param name="config">The label configuration.</param>
        private void ConfigureLabel(LabelStyle label, ILabel config)
        {
            label.ForeColor = GetColour(config.Colour);
            label.IsVisible = config.Visible;
            label.Text = config.Text;

            var font = config.Font;

            label.Underline = font.Underline;
            label.FontName = font.Family;
            label.FontSize = font.Size;
            label.Italic = font.Italic;
            label.Bold = font.Bold;
        }

        /// <summary>
        /// Configures an overlay.
        /// </summary>
        /// <param name="config">The overlay configuration.</param>
        private void ConfigureOverlay(IOverlay config)
        {
            if (overlays.TryGetValue(config.Name, out Overlay? overlay))
            {
                overlay.Font = new Font(config.Font.Family, config.Font.Size);
                overlay.Colour = GetColour(config.Colour);
                overlay.Visible = config.Visible;
            }
        }

        /// <summary>
        /// Configures the overlays.
        /// </summary>
        /// <param name="overlays">An <see cref="IEnumerable{IOverlay}"/> containing the overlay configurations.</param>
        private void ConfigureOverlays(IEnumerable<IOverlay> overlays)
        {
            foreach (var overlay in overlays)
            {
                ConfigureOverlay(overlay);
            }
        }

        /// <summary>
        /// Configures the plot area.
        /// </summary>
        /// <param name="chart">The plot being configured.</param>
        /// <param name="config">The plot area configuration.</param>
        private void ConfigurePlotArea(Plot chart, IPlotArea config)
        {
            chart.DataBackground.Color = GetColour(config.BackColour);

            chart.Layout.Fixed(new PixelPadding(50, 50, 50, 50));

            var majorGridLines = config.Grid.MajorGridLines;
            var minorGridLines = config.Grid.MinorGridLines;

            var grid = chart.Grid;

            if (config.Grid.Visible || majorGridLines.Visible || minorGridLines.Visible)
            {
                chart.ShowGrid();

                grid.MajorLineColor = GetColour(majorGridLines.Colour).WithOpacity(majorGridLines.Opacity);
                grid.MinorLineColor = GetColour(minorGridLines.Colour).WithOpacity(minorGridLines.Opacity);

                grid.MajorLineWidth = majorGridLines.Visible ? 2 : 0;
                grid.MinorLineWidth = minorGridLines.Visible ? 2 : 0;
            }
            else
            {
                chart.HideGrid();
            }

            ConfigurePoints(config.Points);
        }

        /// <summary>
        /// Configures the data points.
        /// </summary>
        /// <param name="config">The data point configuration.</param>
        private void ConfigurePoints(IPoints config)
        {
            if (points != null)
            {
                points.MarkerColor = GetColour(config.Colour);
                points.IsVisible = config.Visible;
                points.MarkerSize = config.Size;
            }
        }

        /// <summary>
        /// Configures the axis scale.
        /// </summary>
        /// <param name="axis">The axis being configured.</param>
        /// <param name="config">The scale configuration.</param>
        private void ConfigureScale(ScottPlot.IAxis axis, IScale config)
        {
            axis.TickLabelStyle.IsVisible = config.Visible;

            ConfigureTickMarks(axis.MajorTickStyle, config.MajorTickMarks);
            ConfigureTickMarks(axis.MinorTickStyle, config.MinorTickMarks);
            ConfigureTickLabels(axis.TickLabelStyle, config.TickLabels);

            if (config.UseCustomTickLabels)
            {
                SetCustomTickLabels(config);
            }

            if (config.Reversed)
            {
                axis.Max = config.Minimum;
                axis.Min = config.Maximum;
            }
            else
            {
                axis.Max = config.Maximum;
                axis.Min = config.Minimum;
            }
        }

        /// <summary>
        /// Configures the tick labels.
        /// </summary>
        /// <param name="tickLabels">The tick labels being configured.</param>
        /// <param name="config">The tick label configuration.</param>
        private void ConfigureTickLabels(LabelStyle tickLabels, ITickLabels config)
        {
            tickLabels.ForeColor = GetColour(config.Colour);
            tickLabels.Rotation = config.Rotation;
            tickLabels.IsVisible = config.Visible;

            var font = config.Font;

            tickLabels.Underline = font.Underline;
            tickLabels.FontName = font.Family;
            tickLabels.FontSize = font.Size;
            tickLabels.Italic = font.Italic;
            tickLabels.Bold = font.Bold;
        }

        /// <summary>
        /// Configures the tick marks.
        /// </summary>
        /// <param name="tickMarks">The tick marks being configured.</param>
        /// <param name="config">The tick mark configuration.</param>
        private void ConfigureTickMarks(TickMarkStyle tickMarks, ITickMarks config)
        {
            tickMarks.Color = GetColour(config.Colour);
            tickMarks.Length = config.Visible ? config.Length : 0;
            tickMarks.Hairline = true;
        }

        /// <summary>
        /// Creates a system font from the configuration provided.
        /// </summary>
        /// <param name="font">An <see cref="IFont"/> that specifies the font family, size and style.</param>
        /// <returns>The required system font.</returns>
        private Font GetFont(IFont font)
        {
            var style = System.Drawing.FontStyle.Regular;

            if (font.Bold) style |= System.Drawing.FontStyle.Bold;
            if (font.Italic) style |= System.Drawing.FontStyle.Italic;
            if (font.Underline) style |= System.Drawing.FontStyle.Underline;

            return new Font(font.Family, font.Size, style);
        }

        /// <summary>
        /// Gets the rendered height of a label.
        /// </summary>
        /// <param name="label">The label whose text height to measure.</param>
        /// <param name="font">The font used to measure the label text.</param>
        /// <returns>The measured height of the label text in pixels.</returns>
        private int GetLabelHeight(ILabel label, Font font)
        {
            Graphics graphics = CreateGraphics();
            var size = graphics.MeasureString(label.Text, font);
            return (int)size.Height;
        }

        /// <summary>
        /// Configures the chart title.
        /// </summary>
        /// <param name="config">The chart configuration.</param>
        private void ConfigureTitle(IChart config)
        {
            labelTitle.BackColor = GetSystemColour(config.BackColour);
            labelTitle.ForeColor = GetSystemColour(config.Title.Colour);

            if (config.Title.Visible)
            {
                var font = GetFont(config.Title.Font);

                var height = GetLabelHeight(config.Title, font);

                labelTitle.Font = font;
                labelTitle.Text = config.Title.Text;
                labelTitle.Height = height + TITLE_PADDING;
            }
            else
            {
                labelTitle.Text = string.Empty;
                labelTitle.Height = TITLE_PADDING;
            }

            chart.Height = Height - labelTitle.Height;
            chart.Top = labelTitle.Height;
        }

        /// <summary>
        /// Gets the current axis limits corrected for any conflicts with the chart configuration.
        /// </summary>
        /// <param name="config">The chart configuration.</param>
        /// <returns>An <see cref="AxisLimits"/> with the corrected axis limits.</returns>
        private AxisLimits GetAxisLimits(IChart config)
        {
            var limits = chart.Plot.Axes.GetLimits();

            if (UseLimitsFromConfig(config, limits))
            {
                limits = new AxisLimits(config.X1.Scale.Minimum, config.X1.Scale.Maximum, config.Y1.Scale.Minimum, config.Y1.Scale.Maximum);
            }

            if (config.X1.Scale.Reversed != limits.HorizontalRange.IsInverted)
            {
                limits = new AxisLimits(limits.Right, limits.Left, limits.Bottom, limits.Top);
            }

            if (config.Y1.Scale.Reversed != limits.VerticalRange.IsInverted)
            {
                limits = new AxisLimits(limits.Left, limits.Right, limits.Top, limits.Bottom);
            }

            return limits;
        }

        /// <summary>
        /// Gets the specifed <see cref="ScottPlot.Color"/>.
        /// </summary>
        /// <param name="colour">The name of the colour or its RGB value.</param>
        /// <returns>The <see cref="ScottPlot.Color"/> specified by the name or RGB value provided.</returns>
        private static ScottPlot.Color GetColour(string colour)
        {
            colour = colour.StartsWith('#') ? colour.Substring(1) : colour;

            var argb = 0;

            if (int.TryParse(colour, out argb))
            {
                return ScottPlot.Color.FromARGB(argb);
            }

            return ScottPlot.Color.FromColor(System.Drawing.Color.FromName(colour));
        }

        /// <summary>
        /// Gets the specifed <see cref="System.Drawing.Color"/>.
        /// </summary>
        /// <param name="colour">The name of the colour or its RGB value.</param>
        /// <returns>The <see cref="System.Drawing.Color"/> specified by the name or RGB value provided.</returns>
        private static System.Drawing.Color GetSystemColour(string colour)
        {
            colour = colour.StartsWith('#') ? colour.Substring(1) : colour;

            var argb = 0;

            if (int.TryParse(colour, out argb))
            {
                return System.Drawing.Color.FromArgb(argb);
            }

            return System.Drawing.Color.FromName(colour);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="config"></param>
        private void SetCustomTickLabels(IScale config)
        {
            var positions = new List<double>();
            var labels = new List<string>();

            foreach (var label in config.CustomTickLabels)
            {
                positions.Add(label.Position);
                labels.Add(label.Text);
            }

            // Need to be generated in the back end and passed in on the dto - will work for temp, spectral class and probably luminosity

            // Need to modify the chart config UI to set secondary axis limits based on primary axiks limits and prevent the user from changing them

            // Need to set the default scale limits and map primary axis values to secondary axis (temp <-> spectral class <-> colour index) and (absolute magnitude <-> relative luminosity (L/Lo) <-> luminosity (W))
            // Need data that works with the different primary scales

            //double[] tickPositions = { 2, 10, 20, 30, 40, 50, 60 };
            //string[] tickLables = { "02", "B0", "A0", "F0", "G0", "K0", "M0" };

            // Need to extend the above to the B1, B2, B3 etc intervals - major tick marks at B0 and B5 or just B0 etc

            // Need to represent scientific notation e.g. 3 X 10^2 but with a superscript ideally

            // Need to fix issue with title vs secondary X axis

            chart.Plot.Axes.Bottom.SetTicks(positions.ToArray(), labels.ToArray());
        }

        /// <summary>
        /// Determines whether or not to use the axis limits from the configuration provided.
        /// </summary>
        /// <param name="config">The chart configuration.</param>
        /// <param name="limits">The current axis limits.</param>
        /// <returns><c>true</c> to use the limits from the chart configuration provided;<c>false</c> otherwise.</returns>
        private bool UseLimitsFromConfig(IChart config, AxisLimits limits)
        {
            if (this.config != null)
            {
                return config.X1.Scale.Minimum != this.config.X1.Scale.Minimum ||
                       config.X1.Scale.Maximum != this.config.X1.Scale.Maximum ||
                       config.Y1.Scale.Minimum != this.config.Y1.Scale.Minimum ||
                       config.Y1.Scale.Maximum != this.config.Y1.Scale.Maximum ||
                       !limits.HasArea;
            }

            return !limits.HasArea;
        }






        // This is all temporary

        Coordinates MouseDownCoordinates;
        Coordinates MouseNowCoordinates;
        CoordinateRect MouseSelectionRect => new(MouseDownCoordinates, MouseNowCoordinates);
        bool MouseIsDown = true;

        bool selectPoints = false;

       
        private void OnMouseDown(object? sender, MouseEventArgs e)
        {
            if (!selectPoints)
                return;

            MouseIsDown = true;
            selector.IsVisible = true;
            MouseDownCoordinates = chart.Plot.GetCoordinates(e.X, e.Y);
            //formsPlot.Interaction.Disable(); TODO - disable the default click-drag-pan behavior 
        }

        private void OnMouseUp(object? sender, MouseEventArgs e)
        {
            if (!selectPoints)
                return;

            MouseIsDown = false;
            selector.IsVisible = false;

            // clear old markers
            chart.Plot.Remove<Marker>();

            // identify selectedPoints
            var selectedPoints = points?.Data.GetScatterPoints().Where(x => MouseSelectionRect.Contains(x));

            // add markers to outline selected points
            foreach (Coordinates selectedPoint in selectedPoints)
            {
                var newMarker = chart.Plot.Add.Marker(selectedPoint);
                newMarker.MarkerStyle.Shape = MarkerShape.OpenCircle;
                newMarker.MarkerStyle.Size = 10;
                newMarker.MarkerStyle.FillColor = Colors.Red.WithAlpha(.2);
                newMarker.MarkerStyle.LineColor = Colors.Red;
                newMarker.MarkerStyle.LineWidth = 2;
            }

            // reset the mouse positions
            MouseDownCoordinates = Coordinates.NaN;
            MouseNowCoordinates = Coordinates.NaN;

            // update the plot
            chart.Refresh();
            //formsPlot.Interaction.Enable(); // re-enable the default click-drag-pan behavior
        }

        private void OnMouseMove(object? sender, MouseEventArgs e)
        {
            if (!MouseIsDown || !selectPoints) return;

            MouseNowCoordinates = chart.Plot.GetCoordinates(e.X, e.Y);
            selector.CoordinateRect = MouseSelectionRect;
            chart.Refresh();
        }
    }
}
