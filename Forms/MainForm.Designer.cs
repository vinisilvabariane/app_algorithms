using Algoritimos.Controls;

namespace Algoritimos.Forms
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            // ---- Top header (also serves as the custom title bar) -----------
            var headerPanel = new Panel();
            var titleLabel = new Label();
            var subtitleLabel = new Label();
            var windowControlsPanel = new FlowLayoutPanel();
            MinimizeButton = new Button();
            MaximizeRestoreButton = new Button();
            CloseButton = new Button();

            // ---- Toolbar (sample size + algorithms) -------------------------
            var sampleSizeRow = new TableLayoutPanel();
            var sampleSizeLabel = new Label();
            var algorithmsTable = new TableLayoutPanel();
            var toolbarDivider = new Panel();

            Sample1kButton = new Button();
            Sample10kButton = new Button();
            Sample100kButton = new Button();

            BubbleButton = new Button();
            ImprovedBubbleButton = new Button();
            InsertionButton = new Button();
            SelectionButton = new Button();
            MergeButton = new Button();
            QuickButton = new Button();
            HeapButton = new Button();
            RadixButton = new Button();
            CancelSortButton = new Button();

            // ---- Progress ----------------------------------------------------
            var progressPanel = new Panel();
            var progressCaptionLabel = new Label();
            progressBar1 = new ProgressBar();

            // ---- Content: results card + chart card --------------------------
            var contentPanel = new Panel();
            var resultsCardBorder = new Panel();
            var resultsCard = new Panel();
            var lblResultsTitle = new Label();
            var resultsDivider = new Panel();
            var lblTimeCaption = new Label();
            var lblComparisonsCaption = new Label();
            var lblSwapsCaption = new Label();
            lblStatus = new Label();
            lblTimeValue = new Label();
            lblComparisonsValue = new Label();
            lblSwapsValue = new Label();

            var gutterPanel = new Panel();
            var chartCardBorder = new Panel();
            var chartCard = new Panel();
            sortChart = new SortChartControl();

            headerPanel.SuspendLayout();
            windowControlsPanel.SuspendLayout();
            sampleSizeRow.SuspendLayout();
            algorithmsTable.SuspendLayout();
            progressPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            resultsCardBorder.SuspendLayout();
            resultsCard.SuspendLayout();
            chartCardBorder.SuspendLayout();
            chartCard.SuspendLayout();
            SuspendLayout();

            //
            // headerPanel — replaces the native Windows title bar. Dragging an
            // empty area of it (or the title text) moves the window; the OS
            // resize border is recreated via a WM_NCHITTEST hook in MainForm.cs.
            //
            headerPanel.BackColor = ColorHeaderBg;
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 76;
            headerPanel.Controls.Add(subtitleLabel);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(windowControlsPanel);
            headerPanel.MouseDown += TitleBar_MouseDown;
            headerPanel.DoubleClick += TitleBar_DoubleClick;

            //
            // titleLabel
            //
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(24, 12);
            titleLabel.Text = "Análise de Algoritmos";
            titleLabel.MouseDown += TitleBar_MouseDown;
            titleLabel.DoubleClick += TitleBar_DoubleClick;

            //
            // subtitleLabel
            //
            subtitleLabel.AutoSize = true;
            subtitleLabel.Font = new Font("Segoe UI", 9.5F);
            subtitleLabel.ForeColor = Color.FromArgb(203, 213, 225);
            subtitleLabel.Location = new Point(26, 46);
            subtitleLabel.Text = "Compare tempo, comparações e trocas entre algoritmos de ordenação";
            subtitleLabel.MouseDown += TitleBar_MouseDown;
            subtitleLabel.DoubleClick += TitleBar_DoubleClick;

            //
            // window control buttons (minimize / maximize-restore / close) —
            // hosted in a right-docked FlowLayoutPanel instead of manual
            // Location+Anchor math, which caches the wrong "distance from the
            // right edge" while the header's real Dock-resolved width isn't
            // established yet (whole tree is still under SuspendLayout here).
            //
            const int windowButtonWidth = 46;

            ConfigureWindowControlButton(MinimizeButton, "─", isClose: false);
            MinimizeButton.Size = new Size(windowButtonWidth, headerPanel.Height);
            MinimizeButton.Margin = new Padding(0);
            MinimizeButton.Click += MinimizeButton_Click;

            ConfigureWindowControlButton(MaximizeRestoreButton, "□", isClose: false);
            MaximizeRestoreButton.Size = new Size(windowButtonWidth, headerPanel.Height);
            MaximizeRestoreButton.Margin = new Padding(0);
            MaximizeRestoreButton.Click += MaximizeRestoreButton_Click;

            ConfigureWindowControlButton(CloseButton, "×", isClose: true);
            CloseButton.Size = new Size(windowButtonWidth, headerPanel.Height);
            CloseButton.Margin = new Padding(0);
            CloseButton.Click += CloseButton_Click;

            //
            // windowControlsPanel
            //
            windowControlsPanel.Dock = DockStyle.Right;
            windowControlsPanel.AutoSize = true;
            windowControlsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            windowControlsPanel.WrapContents = false;
            windowControlsPanel.FlowDirection = FlowDirection.LeftToRight;
            windowControlsPanel.Margin = new Padding(0);
            windowControlsPanel.Padding = new Padding(0);
            windowControlsPanel.BackColor = ColorHeaderBg;
            windowControlsPanel.Controls.Add(MinimizeButton);
            windowControlsPanel.Controls.Add(MaximizeRestoreButton);
            windowControlsPanel.Controls.Add(CloseButton);

            //
            // toolbarDivider
            //
            toolbarDivider.BackColor = ColorBorder;
            toolbarDivider.Dock = DockStyle.Top;
            toolbarDivider.Height = 1;

            //
            // sampleSizeLabel
            //
            sampleSizeLabel.AutoSize = true;
            sampleSizeLabel.Dock = DockStyle.Fill;
            sampleSizeLabel.TextAlign = ContentAlignment.MiddleLeft;
            sampleSizeLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            sampleSizeLabel.ForeColor = ColorTextDark;
            sampleSizeLabel.Margin = new Padding(0, 0, 12, 0);
            sampleSizeLabel.Text = "Tamanho da amostra:";

            //
            // sample size buttons (manually managed selection, not RadioButton —
            // WinForms' Appearance.Button radio style ignores custom colors under
            // visual styles and renders inconsistently)
            //
            ConfigureSampleSizeButton(Sample1kButton, "1.000 elementos");
            ConfigureSampleSizeButton(Sample10kButton, "10.000 elementos");
            ConfigureSampleSizeButton(Sample100kButton, "100.000 elementos");

            //
            // CancelSortButton
            //
            ConfigureDangerButton(CancelSortButton, "Cancelar");
            CancelSortButton.AutoSize = true;
            CancelSortButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            CancelSortButton.Dock = DockStyle.Fill;
            CancelSortButton.MinimumSize = new Size(120, 0);
            CancelSortButton.Margin = new Padding(16, 4, 0, 4);
            CancelSortButton.Enabled = false;
            CancelSortButton.BackColor = ColorDisabled;
            CancelSortButton.Click += CancelSortButton_Click;

            //
            // sampleSizeRow — single-row table, columns never wrap onto a hidden
            // second line the way a FlowLayoutPanel could under a wide font/DPI.
            //
            sampleSizeRow.BackColor = Color.White;
            sampleSizeRow.Dock = DockStyle.Top;
            sampleSizeRow.Height = 66;
            sampleSizeRow.Padding = new Padding(24, 0, 24, 0);
            sampleSizeRow.ColumnCount = 6;
            sampleSizeRow.RowCount = 1;
            sampleSizeRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            sampleSizeRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            sampleSizeRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            sampleSizeRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            sampleSizeRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            sampleSizeRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            sampleSizeRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            sampleSizeRow.Controls.Add(sampleSizeLabel, 0, 0);
            sampleSizeRow.Controls.Add(Sample1kButton, 1, 0);
            sampleSizeRow.Controls.Add(Sample10kButton, 2, 0);
            sampleSizeRow.Controls.Add(Sample100kButton, 3, 0);
            sampleSizeRow.Controls.Add(CancelSortButton, 5, 0);

            //
            // algorithm buttons — fixed 4x2 grid, no wrapping regardless of window width
            //
            ConfigurePrimaryButton(BubbleButton, "Bubble Sort");
            BubbleButton.Click += BubbleSortButton_Click;

            ConfigurePrimaryButton(ImprovedBubbleButton, "Improved Bubble Sort");
            ImprovedBubbleButton.Click += ImprovedBubbleSortButton_Click;

            ConfigurePrimaryButton(InsertionButton, "Insertion Sort");
            InsertionButton.Click += InsertionSortButton_Click;

            ConfigurePrimaryButton(SelectionButton, "Selection Sort");
            SelectionButton.Click += SelectionSortButton_Click;

            ConfigurePrimaryButton(MergeButton, "Merge Sort");
            MergeButton.Click += MergeSortButton_Click;

            ConfigurePrimaryButton(QuickButton, "Quick Sort");
            QuickButton.Click += QuickSortButton_Click;

            ConfigurePrimaryButton(HeapButton, "Heap Sort");
            HeapButton.Click += HeapSortButton_Click;

            ConfigurePrimaryButton(RadixButton, "Radix Sort");
            RadixButton.Click += RadixSortButton_Click;

            //
            // algorithmsTable
            //
            algorithmsTable.BackColor = Color.White;
            algorithmsTable.Dock = DockStyle.Top;
            algorithmsTable.Height = 160;
            algorithmsTable.Padding = new Padding(24, 10, 24, 10);
            algorithmsTable.ColumnCount = 4;
            algorithmsTable.RowCount = 2;
            for (int i = 0; i < 4; i++)
            {
                algorithmsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }
            for (int i = 0; i < 2; i++)
            {
                algorithmsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            }
            algorithmsTable.Controls.Add(BubbleButton, 0, 0);
            algorithmsTable.Controls.Add(ImprovedBubbleButton, 1, 0);
            algorithmsTable.Controls.Add(InsertionButton, 2, 0);
            algorithmsTable.Controls.Add(SelectionButton, 3, 0);
            algorithmsTable.Controls.Add(MergeButton, 0, 1);
            algorithmsTable.Controls.Add(QuickButton, 1, 1);
            algorithmsTable.Controls.Add(HeapButton, 2, 1);
            algorithmsTable.Controls.Add(RadixButton, 3, 1);

            //
            // progressCaptionLabel
            //
            progressCaptionLabel.AutoSize = true;
            progressCaptionLabel.Dock = DockStyle.Top;
            progressCaptionLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            progressCaptionLabel.ForeColor = ColorTextMuted;
            progressCaptionLabel.Height = 18;
            progressCaptionLabel.Text = "PROGRESSO DA EXECUÇÃO";

            //
            // progressBar1
            //
            progressBar1.Dock = DockStyle.Fill;
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;

            //
            // progressPanel
            //
            progressPanel.BackColor = Color.White;
            progressPanel.Dock = DockStyle.Top;
            progressPanel.Height = 56;
            progressPanel.Padding = new Padding(24, 6, 24, 12);
            progressPanel.Controls.Add(progressBar1);
            progressPanel.Controls.Add(progressCaptionLabel);

            //
            // lblResultsTitle
            //
            lblResultsTitle.AutoSize = true;
            lblResultsTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblResultsTitle.ForeColor = ColorTextDark;
            lblResultsTitle.Location = new Point(20, 20);
            lblResultsTitle.Text = "Resultados";

            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9.5F);
            lblStatus.ForeColor = ColorTextMuted;
            lblStatus.Location = new Point(20, 54);
            lblStatus.MaximumSize = new Size(260, 0);
            lblStatus.Text = "Selecione um algoritmo para começar.";

            //
            // resultsDivider
            //
            resultsDivider.BackColor = ColorBorder;
            resultsDivider.Location = new Point(20, 92);
            resultsDivider.Size = new Size(260, 1);

            ConfigureStatCaption(lblTimeCaption, "TEMPO DE EXECUÇÃO", 110);
            ConfigureStatValue(lblTimeValue, "—", 130);

            ConfigureStatCaption(lblComparisonsCaption, "COMPARAÇÕES", 184);
            ConfigureStatValue(lblComparisonsValue, "—", 204);

            ConfigureStatCaption(lblSwapsCaption, "TROCAS", 258);
            ConfigureStatValue(lblSwapsValue, "—", 278);

            //
            // resultsCard
            //
            resultsCard.BackColor = Color.White;
            resultsCard.Dock = DockStyle.Fill;
            resultsCard.Controls.Add(lblSwapsValue);
            resultsCard.Controls.Add(lblSwapsCaption);
            resultsCard.Controls.Add(lblComparisonsValue);
            resultsCard.Controls.Add(lblComparisonsCaption);
            resultsCard.Controls.Add(lblTimeValue);
            resultsCard.Controls.Add(lblTimeCaption);
            resultsCard.Controls.Add(resultsDivider);
            resultsCard.Controls.Add(lblStatus);
            resultsCard.Controls.Add(lblResultsTitle);

            //
            // resultsCardBorder (1px border effect via padding)
            //
            resultsCardBorder.BackColor = ColorBorder;
            resultsCardBorder.Dock = DockStyle.Left;
            resultsCardBorder.Width = 301;
            resultsCardBorder.Padding = new Padding(1);
            resultsCardBorder.Controls.Add(resultsCard);

            //
            // gutterPanel
            //
            gutterPanel.BackColor = Color.Transparent;
            gutterPanel.Dock = DockStyle.Left;
            gutterPanel.Width = 16;

            //
            // sortChart
            //
            sortChart.Dock = DockStyle.Fill;
            sortChart.BackColor = Color.White;

            //
            // chartCard
            //
            chartCard.BackColor = Color.White;
            chartCard.Dock = DockStyle.Fill;
            chartCard.Padding = new Padding(16);
            chartCard.Controls.Add(sortChart);

            //
            // chartCardBorder
            //
            chartCardBorder.BackColor = ColorBorder;
            chartCardBorder.Dock = DockStyle.Fill;
            chartCardBorder.Padding = new Padding(1);
            chartCardBorder.Controls.Add(chartCard);

            //
            // contentPanel
            //
            contentPanel.BackColor = ColorPageBg;
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Padding = new Padding(24, 16, 24, 24);
            contentPanel.Controls.Add(chartCardBorder);
            contentPanel.Controls.Add(gutterPanel);
            contentPanel.Controls.Add(resultsCardBorder);

            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ColorBorder;
            Padding = new Padding(1);
            FormBorderStyle = FormBorderStyle.None;
            ClientSize = new Size(1280, 800);
            MinimumSize = new Size(1100, 700);
            Controls.Add(contentPanel);
            Controls.Add(progressPanel);
            Controls.Add(toolbarDivider);
            Controls.Add(algorithmsTable);
            Controls.Add(sampleSizeRow);
            Controls.Add(headerPanel);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Análise de Algoritmos";
            Load += MainForm_Load;

            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            windowControlsPanel.ResumeLayout(false);
            sampleSizeRow.ResumeLayout(false);
            sampleSizeRow.PerformLayout();
            algorithmsTable.ResumeLayout(false);
            progressPanel.ResumeLayout(false);
            progressPanel.PerformLayout();
            contentPanel.ResumeLayout(false);
            resultsCardBorder.ResumeLayout(false);
            resultsCard.ResumeLayout(false);
            resultsCard.PerformLayout();
            chartCardBorder.ResumeLayout(false);
            chartCard.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void ConfigurePrimaryButton(Button button, string text)
        {
            button.Text = text;
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(6);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ColorPrimaryHover;
            button.FlatAppearance.MouseDownBackColor = ColorPrimaryDown;
            button.BackColor = ColorPrimary;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        private static void ConfigureDangerButton(Button button, string text)
        {
            button.Text = text;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ColorDangerHover;
            button.FlatAppearance.MouseDownBackColor = ColorDangerDown;
            button.BackColor = ColorDanger;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        private void ConfigureSampleSizeButton(Button button, string text)
        {
            button.Text = text;
            button.AutoSize = true;
            button.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button.Dock = DockStyle.Fill;
            button.MinimumSize = new Size(150, 0);
            button.Padding = new Padding(14, 0, 14, 0);
            button.Margin = new Padding(0, 4, 8, 4);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            button.Font = new Font("Segoe UI", 9F);
            button.BackColor = Color.White;
            button.ForeColor = ColorTextDark;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            button.Click += SampleSizeButton_Click;
        }

        private static void ConfigureWindowControlButton(Button button, string glyph, bool isClose)
        {
            button.Text = glyph;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = isClose ? ColorDanger : Color.FromArgb(51, 65, 85);
            button.FlatAppearance.MouseDownBackColor = isClose ? ColorDangerDown : Color.FromArgb(71, 85, 105);
            button.BackColor = ColorHeaderBg;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 11F);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            button.TabStop = false;
        }

        private static void ConfigureStatCaption(Label label, string text, int top)
        {
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label.ForeColor = ColorTextMuted;
            label.Location = new Point(20, top);
            label.Text = text;
        }

        private static void ConfigureStatValue(Label label, string text, int top)
        {
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label.ForeColor = ColorPrimary;
            label.Location = new Point(20, top);
            label.Text = text;
        }

        #endregion

        private Button MinimizeButton;
        private Button MaximizeRestoreButton;
        private Button CloseButton;
        private Button Sample1kButton;
        private Button Sample10kButton;
        private Button Sample100kButton;
        private Button BubbleButton;
        private Button ImprovedBubbleButton;
        private Button InsertionButton;
        private Button SelectionButton;
        private Button MergeButton;
        private Button QuickButton;
        private Button HeapButton;
        private Button RadixButton;
        private Button CancelSortButton;
        private ProgressBar progressBar1;
        private SortChartControl sortChart;
        private Label lblStatus;
        private Label lblTimeValue;
        private Label lblComparisonsValue;
        private Label lblSwapsValue;
    }
}
