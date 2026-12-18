namespace StarLab.UI.Workspace.Documents.Charts
{
    partial class ChartView
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            chart = new ScottPlot.WinForms.FormsPlot();
            labelTitle = new Label();
            SuspendLayout();
            // 
            // chart
            // 
            chart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chart.Location = new Point(0, 17);
            chart.Name = "chart";
            chart.Size = new Size(625, 553);
            chart.TabIndex = 0;
            // 
            // labelTitle
            // 
            labelTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelTitle.Location = new Point(0, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(625, 15);
            labelTitle.TabIndex = 1;
            labelTitle.Text = "Chart Title";
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ChartView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(labelTitle);
            Controls.Add(chart);
            Name = "ChartView";
            Size = new Size(625, 570);
            ResumeLayout(false);
        }

        #endregion

        private ScottPlot.WinForms.FormsPlot chart;
        private Label labelTitle;
    }
}
