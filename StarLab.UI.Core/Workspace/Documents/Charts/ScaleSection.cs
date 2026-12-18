namespace StarLab.UI.Workspace.Documents.Charts
{
    /// <summary>
    /// A <see cref="UserControl"/> that is used to update the settings that control the axis scale.
    /// </summary>
    public partial class ScaleSection : UserControl, ISettingsSection
    {
        private readonly ChartSettings chart; // The chart settings being configured.

        private readonly string key; // A key that identifies the settings by this instance.

        public event EventHandler? SectionChanged; // An event that gets fired whenever any of the section settings is changed.

        /// <summary>
        /// Initialises a new instance of the <see cref="ScaleSection"> class.
        /// </summary>
        /// <param name="chart">The chart settings being configured.</param>
        /// <param name="key">A key that identifies the settings by this instance.</param>
        public ScaleSection(ChartSettings chart, string key)
        {
            InitializeComponent();

            this.chart = chart;
            this.key = key;

            var settings = chart.GetScaleSettings(key);

            textMaximum.Text = settings.Maximum.ToString();
            textMinimum.Text = settings.Minimum.ToString();
            checkAutoScale.Checked = settings.Autoscale;
            checkReversed.Checked = settings.Reversed;

            AttachEventHandlers();
        }

        /// <summary>
        /// Attaches the event handlers for the child <see cref="Control"/>s that comprise this <see cref="UserControl"/>
        /// </summary>
        private void AttachEventHandlers()
        {
            checkAutoScale.CheckStateChanged += OnScaleChanged;
            checkReversed.CheckStateChanged += OnScaleChanged;
            textMaximum.TextChanged += OnScaleChanged;
            textMinimum.TextChanged += OnScaleChanged;
        }

        /// <summary>
        /// Event handler for the <see cref="TextBox.TextChanged"/> and <see cref="CheckBox.CheckStateChanged"> events.
        /// </summary>
        /// <param name="sender">The <see cref="object"> that was the originator of the event.</param>
        /// <param name="e">An <see cref="EventArgs"/> that provides context for the event.</param>
        private void OnScaleChanged(object? sender, EventArgs e)
        {
            var settings = chart.GetScaleSettings(key);

            double.TryParse(textMinimum.Text, out double minimum);
            double.TryParse(textMaximum.Text, out double maximum); 

            if (minimum < maximum)
            {
                if (sender is TextBox textBox)
                {
                    textBox.ForeColor = Color.Black;
                }

                settings.Autoscale = checkAutoScale.Checked;
                settings.Reversed = checkReversed.Checked;
                settings.Minimum = minimum;
                settings.Maximum = maximum;

                SectionChanged?.Invoke(this, new EventArgs());
            }
            else
            {
                if (sender is TextBox textBox)
                {
                    textBox.ForeColor = Color.Red;
                }
            }
        }
    }
}
