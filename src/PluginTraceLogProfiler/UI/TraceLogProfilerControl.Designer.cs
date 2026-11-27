using System;
using System.Drawing;
using System.Windows.Forms;
using Label = System.Windows.Forms.Label;

namespace PluginTraceLogProfiler.UI
{
    partial class TraceLogProfilerControl
    {
        private System.ComponentModel.IContainer components = null;

        private ToolStrip toolStripMain;
        private ToolStripButton tsbQuery;
        private ToolStripSeparator tss1;
        private ToolStripButton tsbLiveStream;
        private ToolStripComboBox tscbLiveInterval;
        private ToolStripSeparator tss2;
        private ToolStripButton tsbCorrelationFilter;
        private ToolStripButton tsbClearFilters;
        private ToolStripSeparator tss3;
        private ToolStripButton tsbBulkPurge;
        private ToolStripButton tsbExportReport;
        private ToolStripSeparator tss4;
        private ToolStripButton tsbSponsor;
        private ToolStripButton tsbClose;

        private Panel pnlHeader;
        private Panel pnlFilterRow1;
        private Panel pnlFilterRow2;
        private Label lblTimePreset;
        private ComboBox cbTimePreset;
        private Label lblAssembly;
        private ComboBox cbAssemblies;
        private Label lblPluginType;
        private ComboBox cbPluginTypes;
        private Label lblEntity;
        private ComboBox cbEntities;

        private Label lblMessage;
        private ComboBox cbMessages;
        private Label lblStage;
        private ComboBox cbStages;
        private Label lblStatus;
        private ComboBox cbStatus;
        private Label lblTopLimit;
        private ComboBox cbTopLimit;
        private Label lblSearch;
        private TextBox txtSearch;
        private CheckBox chkRegex;

        private Panel pnlKpiMetrics;
        private Panel pnlKpiTotal;
        private Label lblKpiTotalVal;
        private Label lblKpiTotalTitle;
        private Panel pnlKpiExceptions;
        private Label lblKpiExceptionsVal;
        private Label lblKpiExceptionsTitle;
        private Panel pnlKpiSlow;
        private Label lblKpiSlowVal;
        private Label lblKpiSlowTitle;
        private Panel pnlKpiAvgLatency;
        private Label lblKpiAvgLatencyVal;
        private Label lblKpiAvgLatencyTitle;
        private Panel pnlKpiStorage;
        private Label lblKpiStorageVal;
        private Label lblKpiStorageTitle;

        private SplitContainer splitMain;
        private DataGridView dgvLogs;
        private TabControl tcDetails;
        private TabPage tpWaterfall;
        private TabPage tpMessageBlock;
        private TabPage tpException;
        private TabPage tpAnalytics;
        private TabPage tpPurge;

        private Panel pnlWaterfallHeader;
        private Label lblWaterfallTitle;
        private Button btnCopyCorrelation;
        private WaterfallTimelinePanel pnlWaterfallCanvas;

        private Panel pnlMessageToolbar;
        private Label lblMsgSearch;
        private TextBox txtMsgSearch;
        private Button btnFindNext;
        private Button btnCopyMessage;
        private RichTextBox rtbMessageBlock;

        private Panel pnlExceptionBanner;
        private Label lblExceptionType;
        private Label lblExceptionMessage;
        private Panel pnlExceptionMethodInfo;
        private Label lblFailingMethod;
        private Label lblFailingLine;
        private Button btnCopyException;
        private RichTextBox rtbExceptionDetails;

        private Panel pnlAnalytics;
        private Label lblAnalyticsTitle;
        private DataGridView dgvPercentiles;
        private DataGridView dgvSlowestSteps;
        private Label lblPercentilesTitle;
        private Label lblSlowestTitle;

        private Panel pnlPurge;
        private Label lblPurgeHeader;
        private Label lblPurgeDesc;
        private RadioButton rbPurgeSuccess;
        private ComboBox cbPurgeSuccessDays;
        private RadioButton rbPurgeAll;
        private ComboBox cbPurgeAllDays;
        private Button btnExecutePurge;
        private ProgressBar pbPurge;
        private Label lblPurgeStatus;

        private System.Windows.Forms.Timer timerLiveStream;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel tslStatus;
        private ToolStripProgressBar tspbProgress;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.toolStripMain = new ToolStrip();
            this.tsbQuery = new ToolStripButton();
            this.tss1 = new ToolStripSeparator();
            this.tsbLiveStream = new ToolStripButton();
            this.tscbLiveInterval = new ToolStripComboBox();
            this.tss2 = new ToolStripSeparator();
            this.tsbCorrelationFilter = new ToolStripButton();
            this.tsbClearFilters = new ToolStripButton();
            this.tss3 = new ToolStripSeparator();
            this.tsbBulkPurge = new ToolStripButton();
            this.tsbExportReport = new ToolStripButton();
            this.tss4 = new ToolStripSeparator();
            this.tsbSponsor = new ToolStripButton();
            this.tsbClose = new ToolStripButton();

            this.pnlHeader = new Panel();
            this.pnlFilterRow1 = new Panel();
            this.pnlFilterRow2 = new Panel();

            this.lblTimePreset = new Label();
            this.cbTimePreset = new ComboBox();
            this.lblAssembly = new Label();
            this.cbAssemblies = new ComboBox();
            this.lblPluginType = new Label();
            this.cbPluginTypes = new ComboBox();
            this.lblEntity = new Label();
            this.cbEntities = new ComboBox();

            this.lblMessage = new Label();
            this.cbMessages = new ComboBox();
            this.lblStage = new Label();
            this.cbStages = new ComboBox();
            this.lblStatus = new Label();
            this.cbStatus = new ComboBox();
            this.lblTopLimit = new Label();
            this.cbTopLimit = new ComboBox();
            this.lblSearch = new Label();
            this.txtSearch = new TextBox();
            this.chkRegex = new CheckBox();

            this.pnlKpiMetrics = new Panel();
            this.pnlKpiTotal = new Panel();
            this.lblKpiTotalVal = new Label();
            this.lblKpiTotalTitle = new Label();
            this.pnlKpiExceptions = new Panel();
            this.lblKpiExceptionsVal = new Label();
            this.lblKpiExceptionsTitle = new Label();
            this.pnlKpiSlow = new Panel();
            this.lblKpiSlowVal = new Label();
            this.lblKpiSlowTitle = new Label();
            this.pnlKpiAvgLatency = new Panel();
            this.lblKpiAvgLatencyVal = new Label();
            this.lblKpiAvgLatencyTitle = new Label();
            this.pnlKpiStorage = new Panel();
            this.lblKpiStorageVal = new Label();
            this.lblKpiStorageTitle = new Label();

            this.splitMain = new SplitContainer();
            this.dgvLogs = new DataGridView();
            this.tcDetails = new TabControl();
            this.tpWaterfall = new TabPage();
            this.tpMessageBlock = new TabPage();
            this.tpException = new TabPage();
            this.tpAnalytics = new TabPage();
            this.tpPurge = new TabPage();

            this.pnlWaterfallHeader = new Panel();
            this.lblWaterfallTitle = new Label();
            this.btnCopyCorrelation = new Button();
            this.pnlWaterfallCanvas = new WaterfallTimelinePanel();

            this.pnlMessageToolbar = new Panel();
            this.lblMsgSearch = new Label();
            this.txtMsgSearch = new TextBox();
            this.btnFindNext = new Button();
            this.btnCopyMessage = new Button();
            this.rtbMessageBlock = new RichTextBox();

            this.pnlExceptionBanner = new Panel();
            this.lblExceptionType = new Label();
            this.lblExceptionMessage = new Label();
            this.pnlExceptionMethodInfo = new Panel();
            this.lblFailingMethod = new Label();
            this.lblFailingLine = new Label();
            this.btnCopyException = new Button();
            this.rtbExceptionDetails = new RichTextBox();

            this.pnlAnalytics = new Panel();
            this.lblAnalyticsTitle = new Label();
            this.lblPercentilesTitle = new Label();
            this.dgvPercentiles = new DataGridView();
            this.lblSlowestTitle = new Label();
            this.dgvSlowestSteps = new DataGridView();

            this.pnlPurge = new Panel();
            this.lblPurgeHeader = new Label();
            this.lblPurgeDesc = new Label();
            this.rbPurgeSuccess = new RadioButton();
            this.cbPurgeSuccessDays = new ComboBox();
            this.rbPurgeAll = new RadioButton();
            this.cbPurgeAllDays = new ComboBox();
            this.btnExecutePurge = new Button();
            this.pbPurge = new ProgressBar();
            this.lblPurgeStatus = new Label();

            this.timerLiveStream = new System.Windows.Forms.Timer(this.components);
            this.statusStrip = new StatusStrip();
            this.tslStatus = new ToolStripStatusLabel();
            this.tspbProgress = new ToolStripProgressBar();

            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).BeginInit();
            this.tcDetails.SuspendLayout();
            this.tpWaterfall.SuspendLayout();
            this.tpMessageBlock.SuspendLayout();
            this.tpException.SuspendLayout();
            this.tpAnalytics.SuspendLayout();
            this.tpPurge.SuspendLayout();
            this.SuspendLayout();

            // toolStripMain
            this.toolStripMain.GripStyle = ToolStripGripStyle.Hidden;
            this.toolStripMain.Items.AddRange(new ToolStripItem[] {
                this.tsbQuery, this.tss1,
                this.tsbLiveStream, this.tscbLiveInterval, this.tss2,
                this.tsbCorrelationFilter, this.tsbClearFilters, this.tss3,
                this.tsbBulkPurge, this.tsbExportReport, this.tss4,
                this.tsbClose, this.tsbSponsor
            });
            this.toolStripMain.Location = new Point(0, 0);
            this.toolStripMain.Name = "toolStripMain";
            this.toolStripMain.Size = new Size(1280, 28);
            this.toolStripMain.TabIndex = 0;

            this.tsbQuery.Text = "⚡ Query Logs";
            this.tsbQuery.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.tsbQuery.ForeColor = Color.FromArgb(13, 110, 253);

            this.tsbLiveStream.Text = "🔴 Live Stream: OFF";
            this.tsbLiveStream.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.tscbLiveInterval.DropDownStyle = ComboBoxStyle.DropDownList;
            this.tscbLiveInterval.Items.AddRange(new object[] { "Interval: 2s", "Interval: 3s", "Interval: 5s", "Interval: 10s" });
            this.tscbLiveInterval.SelectedIndex = 1;
            this.tscbLiveInterval.Size = new Size(110, 25);

            this.tsbCorrelationFilter.Text = "🔗 Filter Correlation";
            this.tsbClearFilters.Text = "🔄 Reset Filters";
            this.tsbBulkPurge.Text = "🧹 Bulk Purge";
            this.tsbExportReport.Text = "📥 Export Report";

            this.tsbClose.Alignment = ToolStripItemAlignment.Right;
            this.tsbClose.Text = "✕ Close";

            this.tsbSponsor.Alignment = ToolStripItemAlignment.Right;
            this.tsbSponsor.Text = "❤ Sponsor / Pro";
            this.tsbSponsor.ForeColor = Color.FromArgb(214, 51, 132);
            this.tsbSponsor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            // pnlHeader (Filter Rows + KPI Cards)
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Height = 158;
            this.pnlHeader.BackColor = Color.White;
            this.pnlHeader.Padding = new Padding(10, 8, 10, 6);

            // pnlFilterRow1
            this.pnlFilterRow1.Dock = DockStyle.Top;
            this.pnlFilterRow1.Height = 32;

            // Row 1 Controls: TimePreset, Assembly, PluginType, Entity
            this.lblTimePreset.Text = "Time Range:";
            this.lblTimePreset.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblTimePreset.Location = new Point(0, 6);
            this.lblTimePreset.Size = new Size(75, 20);

            this.cbTimePreset.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbTimePreset.Location = new Point(80, 4);
            this.cbTimePreset.Size = new Size(140, 23);
            this.cbTimePreset.Items.AddRange(new object[] { "Last 15 Minutes", "Last 1 Hour", "Last 24 Hours (Default)", "Today", "Last 7 Days", "All Logs (Top)" });
            this.cbTimePreset.SelectedIndex = 2;

            this.lblAssembly.Text = "Assembly:";
            this.lblAssembly.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblAssembly.Location = new Point(230, 6);
            this.lblAssembly.Size = new Size(65, 20);

            this.cbAssemblies.DropDownStyle = ComboBoxStyle.DropDown;
            this.cbAssemblies.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.cbAssemblies.AutoCompleteSource = AutoCompleteSource.ListItems;
            this.cbAssemblies.Location = new Point(300, 4);
            this.cbAssemblies.Size = new Size(200, 23);

            this.lblPluginType.Text = "Plugin Type:";
            this.lblPluginType.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblPluginType.Location = new Point(510, 6);
            this.lblPluginType.Size = new Size(80, 20);

            this.cbPluginTypes.DropDownStyle = ComboBoxStyle.DropDown;
            this.cbPluginTypes.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.cbPluginTypes.AutoCompleteSource = AutoCompleteSource.ListItems;
            this.cbPluginTypes.Location = new Point(595, 4);
            this.cbPluginTypes.Size = new Size(240, 23);

            this.lblEntity.Text = "Entity:";
            this.lblEntity.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblEntity.Location = new Point(845, 6);
            this.lblEntity.Size = new Size(45, 20);

            this.cbEntities.DropDownStyle = ComboBoxStyle.DropDown;
            this.cbEntities.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.cbEntities.AutoCompleteSource = AutoCompleteSource.ListItems;
            this.cbEntities.Location = new Point(895, 4);
            this.cbEntities.Size = new Size(160, 23);

            this.pnlFilterRow1.Controls.AddRange(new Control[] {
                this.lblTimePreset, this.cbTimePreset,
                this.lblAssembly, this.cbAssemblies,
                this.lblPluginType, this.cbPluginTypes,
                this.lblEntity, this.cbEntities
            });

            // pnlFilterRow2
            this.pnlFilterRow2.Dock = DockStyle.Top;
            this.pnlFilterRow2.Height = 34;

            // Row 2 Controls: Message, Stage, Status, TopLimit, Search, Regex
            this.lblMessage.Text = "Message:";
            this.lblMessage.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblMessage.Location = new Point(0, 6);
            this.lblMessage.Size = new Size(75, 20);

            this.cbMessages.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbMessages.Location = new Point(80, 4);
            this.cbMessages.Size = new Size(140, 23);
            this.cbMessages.Items.AddRange(new object[] { "[All Messages]", "Create", "Update", "Delete", "RetrieveMultiple", "Associate", "Disassociate", "ExecuteWorkflow" });
            this.cbMessages.SelectedIndex = 0;

            this.lblStage.Text = "Stage:";
            this.lblStage.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblStage.Location = new Point(230, 6);
            this.lblStage.Size = new Size(65, 20);

            this.cbStages.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbStages.Location = new Point(300, 4);
            this.cbStages.Size = new Size(200, 23);
            this.cbStages.Items.AddRange(new object[] { "[All Stages]", "Pre-Validation (10)", "Pre-Operation (20)", "Main Operation (30)", "Post-Operation (40)" });
            this.cbStages.SelectedIndex = 0;

            this.lblStatus.Text = "Status:";
            this.lblStatus.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblStatus.Location = new Point(510, 6);
            this.lblStatus.Size = new Size(80, 20);

            this.cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbStatus.Location = new Point(595, 4);
            this.cbStatus.Size = new Size(140, 23);
            this.cbStatus.Items.AddRange(new object[] { "All Logs", "❌ Exceptions Only", "⚠️ Slow Only (>2s)", "✅ Success Only" });
            this.cbStatus.SelectedIndex = 0;

            this.lblTopLimit.Text = "Limit:";
            this.lblTopLimit.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblTopLimit.Location = new Point(745, 6);
            this.lblTopLimit.Size = new Size(40, 20);

            this.cbTopLimit.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbTopLimit.Location = new Point(790, 4);
            this.cbTopLimit.Size = new Size(85, 23);
            this.cbTopLimit.Items.AddRange(new object[] { "100", "250", "500", "1000", "2000" });
            this.cbTopLimit.SelectedIndex = 2;

            this.lblSearch.Text = "Search:";
            this.lblSearch.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblSearch.Location = new Point(885, 6);
            this.lblSearch.Size = new Size(50, 20);

            this.txtSearch.Location = new Point(940, 4);
            this.txtSearch.Size = new Size(160, 23);

            this.chkRegex.Text = "Regex";
            this.chkRegex.Location = new Point(1110, 6);
            this.chkRegex.Size = new Size(60, 20);

            this.pnlFilterRow2.Controls.AddRange(new Control[] {
                this.lblMessage, this.cbMessages,
                this.lblStage, this.cbStages,
                this.lblStatus, this.cbStatus,
                this.lblTopLimit, this.cbTopLimit,
                this.lblSearch, this.txtSearch,
                this.chkRegex
            });

            // pnlKpiMetrics (5 summary cards)
            this.pnlKpiMetrics.Dock = DockStyle.Top;
            this.pnlKpiMetrics.Height = 72;
            this.pnlKpiMetrics.Padding = new Padding(0, 4, 0, 0);

            // KPI 1: Total Logs
            this.pnlKpiTotal.Size = new Size(190, 64);
            this.pnlKpiTotal.Location = new Point(0, 4);
            this.pnlKpiTotal.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKpiTotal.BackColor = Color.FromArgb(244, 247, 254);

            this.lblKpiTotalVal.Text = "0";
            this.lblKpiTotalVal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblKpiTotalVal.ForeColor = Color.FromArgb(13, 110, 253);
            this.lblKpiTotalVal.Location = new Point(8, 6);
            this.lblKpiTotalVal.Size = new Size(170, 30);

            this.lblKpiTotalTitle.Text = "TOTAL LOGS";
            this.lblKpiTotalTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblKpiTotalTitle.ForeColor = Color.FromArgb(108, 117, 125);
            this.lblKpiTotalTitle.Location = new Point(10, 38);
            this.lblKpiTotalTitle.Size = new Size(170, 18);

            this.pnlKpiTotal.Controls.AddRange(new Control[] { this.lblKpiTotalVal, this.lblKpiTotalTitle });

            // KPI 2: Exceptions
            this.pnlKpiExceptions.Size = new Size(190, 64);
            this.pnlKpiExceptions.Location = new Point(200, 4);
            this.pnlKpiExceptions.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKpiExceptions.BackColor = Color.FromArgb(254, 242, 242);

            this.lblKpiExceptionsVal.Text = "0";
            this.lblKpiExceptionsVal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblKpiExceptionsVal.ForeColor = Color.FromArgb(220, 53, 69);
            this.lblKpiExceptionsVal.Location = new Point(8, 6);
            this.lblKpiExceptionsVal.Size = new Size(170, 30);

            this.lblKpiExceptionsTitle.Text = "EXCEPTIONS / FAILS";
            this.lblKpiExceptionsTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblKpiExceptionsTitle.ForeColor = Color.FromArgb(108, 117, 125);
            this.lblKpiExceptionsTitle.Location = new Point(10, 38);
            this.lblKpiExceptionsTitle.Size = new Size(170, 18);

            this.pnlKpiExceptions.Controls.AddRange(new Control[] { this.lblKpiExceptionsVal, this.lblKpiExceptionsTitle });

            // KPI 3: Slow Steps (>2s)
            this.pnlKpiSlow.Size = new Size(190, 64);
            this.pnlKpiSlow.Location = new Point(400, 4);
            this.pnlKpiSlow.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKpiSlow.BackColor = Color.FromArgb(255, 248, 235);

            this.lblKpiSlowVal.Text = "0";
            this.lblKpiSlowVal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblKpiSlowVal.ForeColor = Color.FromArgb(217, 119, 6);
            this.lblKpiSlowVal.Location = new Point(8, 6);
            this.lblKpiSlowVal.Size = new Size(170, 30);

            this.lblKpiSlowTitle.Text = "SLOW STEPS (>2s)";
            this.lblKpiSlowTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblKpiSlowTitle.ForeColor = Color.FromArgb(108, 117, 125);
            this.lblKpiSlowTitle.Location = new Point(10, 38);
            this.lblKpiSlowTitle.Size = new Size(170, 18);

            this.pnlKpiSlow.Controls.AddRange(new Control[] { this.lblKpiSlowVal, this.lblKpiSlowTitle });

            // KPI 4: Avg / P95 Latency
            this.pnlKpiAvgLatency.Size = new Size(200, 64);
            this.pnlKpiAvgLatency.Location = new Point(600, 4);
            this.pnlKpiAvgLatency.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKpiAvgLatency.BackColor = Color.FromArgb(245, 243, 255);

            this.lblKpiAvgLatencyVal.Text = "0 ms (P95: 0 ms)";
            this.lblKpiAvgLatencyVal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblKpiAvgLatencyVal.ForeColor = Color.FromArgb(124, 58, 237);
            this.lblKpiAvgLatencyVal.Location = new Point(8, 8);
            this.lblKpiAvgLatencyVal.Size = new Size(185, 28);

            this.lblKpiAvgLatencyTitle.Text = "AVG / P95 LATENCY";
            this.lblKpiAvgLatencyTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblKpiAvgLatencyTitle.ForeColor = Color.FromArgb(108, 117, 125);
            this.lblKpiAvgLatencyTitle.Location = new Point(10, 38);
            this.lblKpiAvgLatencyTitle.Size = new Size(180, 18);

            this.pnlKpiAvgLatency.Controls.AddRange(new Control[] { this.lblKpiAvgLatencyVal, this.lblKpiAvgLatencyTitle });

            // KPI 5: Storage
            this.pnlKpiStorage.Size = new Size(190, 64);
            this.pnlKpiStorage.Location = new Point(810, 4);
            this.pnlKpiStorage.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKpiStorage.BackColor = Color.FromArgb(248, 249, 250);

            this.lblKpiStorageVal.Text = "0 KB";
            this.lblKpiStorageVal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblKpiStorageVal.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblKpiStorageVal.Location = new Point(8, 6);
            this.lblKpiStorageVal.Size = new Size(170, 30);

            this.lblKpiStorageTitle.Text = "STORAGE ESTIMATE";
            this.lblKpiStorageTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblKpiStorageTitle.ForeColor = Color.FromArgb(108, 117, 125);
            this.lblKpiStorageTitle.Location = new Point(10, 38);
            this.lblKpiStorageTitle.Size = new Size(170, 18);

            this.pnlKpiStorage.Controls.AddRange(new Control[] { this.lblKpiStorageVal, this.lblKpiStorageTitle });

            this.pnlKpiMetrics.Controls.AddRange(new Control[] {
                this.pnlKpiTotal, this.pnlKpiExceptions, this.pnlKpiSlow, this.pnlKpiAvgLatency, this.pnlKpiStorage
            });

            this.pnlHeader.Controls.AddRange(new Control[] {
                this.pnlKpiMetrics, this.pnlFilterRow2, this.pnlFilterRow1
            });

            // splitMain (Vertical Split: Top DataGridView, Bottom TabControl)
            this.splitMain.Dock = DockStyle.Fill;
            this.splitMain.Orientation = Orientation.Horizontal;
            this.splitMain.SplitterDistance = 320;
            this.splitMain.SplitterWidth = 6;

            // dgvLogs
            this.dgvLogs.Dock = DockStyle.Fill;
            this.dgvLogs.AllowUserToAddRows = false;
            this.dgvLogs.AllowUserToDeleteRows = false;
            this.dgvLogs.AllowUserToResizeRows = false;
            this.dgvLogs.ReadOnly = true;
            this.dgvLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvLogs.MultiSelect = false;
            this.dgvLogs.BackgroundColor = Color.White;
            this.dgvLogs.BorderStyle = BorderStyle.None;
            this.dgvLogs.RowHeadersVisible = false;
            this.dgvLogs.EnableHeadersVisualStyles = false;
            this.dgvLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLogs.ColumnHeadersHeight = 30;
            this.dgvLogs.RowTemplate.Height = 26;
            this.dgvLogs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 239, 245);
            this.dgvLogs.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvLogs.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(50, 60, 75);

            this.splitMain.Panel1.Controls.Add(this.dgvLogs);

            // tcDetails (Bottom Inspector Tabs)
            this.tcDetails.Dock = DockStyle.Fill;
            this.tcDetails.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.tcDetails.Controls.AddRange(new TabPage[] {
                this.tpWaterfall, this.tpMessageBlock, this.tpException, this.tpAnalytics, this.tpPurge
            });

            // 1. tpWaterfall
            this.tpWaterfall.Text = "🌊 Transaction Waterfall Timeline";
            this.tpWaterfall.BackColor = Color.White;
            this.pnlWaterfallHeader.Dock = DockStyle.Top;
            this.pnlWaterfallHeader.Height = 36;
            this.pnlWaterfallHeader.BackColor = Color.FromArgb(243, 246, 250);
            this.lblWaterfallTitle.Text = "Transaction Correlation Timeline";
            this.lblWaterfallTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblWaterfallTitle.Location = new Point(12, 9);
            this.lblWaterfallTitle.Size = new Size(600, 20);

            this.btnCopyCorrelation.Text = "📋 Copy Correlation ID";
            this.btnCopyCorrelation.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnCopyCorrelation.Location = new Point(1080, 5);
            this.btnCopyCorrelation.Size = new Size(160, 26);

            this.pnlWaterfallHeader.Controls.AddRange(new Control[] { this.lblWaterfallTitle, this.btnCopyCorrelation });
            this.pnlWaterfallCanvas.Dock = DockStyle.Fill;
            this.tpWaterfall.Controls.AddRange(new Control[] { this.pnlWaterfallCanvas, this.pnlWaterfallHeader });

            // 2. tpMessageBlock
            this.tpMessageBlock.Text = "📜 Log Message Block";
            this.tpMessageBlock.BackColor = Color.White;

            this.pnlMessageToolbar.Dock = DockStyle.Top;
            this.pnlMessageToolbar.Height = 36;
            this.pnlMessageToolbar.BackColor = Color.FromArgb(248, 249, 250);

            this.lblMsgSearch.Text = "Find in Log:";
            this.lblMsgSearch.Location = new Point(12, 9);
            this.lblMsgSearch.Size = new Size(75, 20);

            this.txtMsgSearch.Location = new Point(90, 6);
            this.txtMsgSearch.Size = new Size(200, 23);

            this.btnFindNext.Text = "🔍 Find Next";
            this.btnFindNext.Location = new Point(300, 5);
            this.btnFindNext.Size = new Size(95, 26);

            this.btnCopyMessage.Text = "📋 Copy Message";
            this.btnCopyMessage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnCopyMessage.Location = new Point(1110, 5);
            this.btnCopyMessage.Size = new Size(130, 26);

            this.pnlMessageToolbar.Controls.AddRange(new Control[] {
                this.lblMsgSearch, this.txtMsgSearch, this.btnFindNext, this.btnCopyMessage
            });

            this.rtbMessageBlock.Dock = DockStyle.Fill;
            this.rtbMessageBlock.Font = new Font("Consolas", 10F, FontStyle.Regular);
            this.rtbMessageBlock.ReadOnly = true;
            this.rtbMessageBlock.BackColor = Color.FromArgb(250, 252, 255);
            this.rtbMessageBlock.BorderStyle = BorderStyle.None;

            this.tpMessageBlock.Controls.AddRange(new Control[] { this.rtbMessageBlock, this.pnlMessageToolbar });

            // 3. tpException
            this.tpException.Text = "🛑 Decoded Exception & Stack Trace";
            this.tpException.BackColor = Color.White;

            this.pnlExceptionBanner.Dock = DockStyle.Top;
            this.pnlExceptionBanner.Height = 65;
            this.pnlExceptionBanner.BackColor = Color.FromArgb(254, 242, 242);
            this.pnlExceptionBanner.Padding = new Padding(12, 8, 12, 6);

            this.lblExceptionType.Dock = DockStyle.Top;
            this.lblExceptionType.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblExceptionType.ForeColor = Color.FromArgb(185, 28, 28);
            this.lblExceptionType.Text = "No Exception";
            this.lblExceptionType.Height = 22;

            this.lblExceptionMessage.Dock = DockStyle.Fill;
            this.lblExceptionMessage.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblExceptionMessage.ForeColor = Color.FromArgb(80, 20, 20);
            this.lblExceptionMessage.Text = "Selected plugin completed successfully without throwing exceptions.";

            this.pnlExceptionBanner.Controls.AddRange(new Control[] { this.lblExceptionMessage, this.lblExceptionType });

            this.pnlExceptionMethodInfo.Dock = DockStyle.Top;
            this.pnlExceptionMethodInfo.Height = 36;
            this.pnlExceptionMethodInfo.BackColor = Color.FromArgb(248, 250, 252);

            this.lblFailingMethod.Text = "Failing Method: N/A";
            this.lblFailingMethod.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblFailingMethod.Location = new Point(12, 9);
            this.lblFailingMethod.Size = new Size(500, 20);

            this.lblFailingLine.Text = "Source Line: N/A";
            this.lblFailingLine.Location = new Point(520, 9);
            this.lblFailingLine.Size = new Size(300, 20);

            this.btnCopyException.Text = "📋 Copy Demangled Exception";
            this.btnCopyException.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnCopyException.Location = new Point(1040, 5);
            this.btnCopyException.Size = new Size(200, 26);

            this.pnlExceptionMethodInfo.Controls.AddRange(new Control[] {
                this.lblFailingMethod, this.lblFailingLine, this.btnCopyException
            });

            this.rtbExceptionDetails.Dock = DockStyle.Fill;
            this.rtbExceptionDetails.Font = new Font("Consolas", 9.5F, FontStyle.Regular);
            this.rtbExceptionDetails.ReadOnly = true;
            this.rtbExceptionDetails.BackColor = Color.FromArgb(255, 252, 252);
            this.rtbExceptionDetails.BorderStyle = BorderStyle.None;

            this.tpException.Controls.AddRange(new Control[] {
                this.rtbExceptionDetails, this.pnlExceptionMethodInfo, this.pnlExceptionBanner
            });

            // 4. tpAnalytics
            this.tpAnalytics.Text = "📊 Latency & Performance Breakdown";
            this.tpAnalytics.BackColor = Color.White;

            this.pnlAnalytics.Dock = DockStyle.Fill;
            this.pnlAnalytics.Padding = new Padding(15);

            this.lblAnalyticsTitle.Text = "Plugin Latency Profiles & Execution Percentiles";
            this.lblAnalyticsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblAnalyticsTitle.Location = new Point(15, 12);
            this.lblAnalyticsTitle.Size = new Size(600, 25);

            this.lblPercentilesTitle.Text = "Latency Percentiles (ms):";
            this.lblPercentilesTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblPercentilesTitle.Location = new Point(15, 45);
            this.lblPercentilesTitle.Size = new Size(200, 20);

            this.dgvPercentiles.Location = new Point(18, 70);
            this.dgvPercentiles.Size = new Size(500, 90);
            this.dgvPercentiles.AllowUserToAddRows = false;
            this.dgvPercentiles.ReadOnly = true;
            this.dgvPercentiles.RowHeadersVisible = false;
            this.dgvPercentiles.BackgroundColor = Color.White;

            this.lblSlowestTitle.Text = "Top Slowest Plugin Execution Steps:";
            this.lblSlowestTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblSlowestTitle.Location = new Point(15, 175);
            this.lblSlowestTitle.Size = new Size(300, 20);

            this.dgvSlowestSteps.Location = new Point(18, 200);
            this.dgvSlowestSteps.Size = new Size(850, 150);
            this.dgvSlowestSteps.AllowUserToAddRows = false;
            this.dgvSlowestSteps.ReadOnly = true;
            this.dgvSlowestSteps.RowHeadersVisible = false;
            this.dgvSlowestSteps.BackgroundColor = Color.White;

            this.pnlAnalytics.Controls.AddRange(new Control[] {
                this.lblAnalyticsTitle, this.lblPercentilesTitle, this.dgvPercentiles,
                this.lblSlowestTitle, this.dgvSlowestSteps
            });
            this.tpAnalytics.Controls.Add(this.pnlAnalytics);

            // 5. tpPurge
            this.tpPurge.Text = "🧹 Storage Footprint & Purge Wizard";
            this.tpPurge.BackColor = Color.White;

            this.pnlPurge.Dock = DockStyle.Fill;
            this.pnlPurge.Padding = new Padding(25);

            this.lblPurgeHeader.Text = "Dataverse Plugin Trace Log Storage Cleanup";
            this.lblPurgeHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblPurgeHeader.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblPurgeHeader.Location = new Point(25, 20);
            this.lblPurgeHeader.Size = new Size(600, 28);

            this.lblPurgeDesc.Text = "Plugin trace logs consume database capacity. Safely purge completed success traces while keeping failure records for auditing.";
            this.lblPurgeDesc.Location = new Point(25, 52);
            this.lblPurgeDesc.Size = new Size(700, 35);

            this.rbPurgeSuccess.Text = "Delete SUCCESSFUL traces older than:";
            this.rbPurgeSuccess.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.rbPurgeSuccess.Location = new Point(30, 95);
            this.rbPurgeSuccess.Size = new Size(260, 25);
            this.rbPurgeSuccess.Checked = true;

            this.cbPurgeSuccessDays.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbPurgeSuccessDays.Location = new Point(300, 95);
            this.cbPurgeSuccessDays.Size = new Size(130, 23);
            this.cbPurgeSuccessDays.Items.AddRange(new object[] { "7 Days", "14 Days", "30 Days", "60 Days" });
            this.cbPurgeSuccessDays.SelectedIndex = 1;

            this.rbPurgeAll.Text = "Delete ALL traces (including errors) older than:";
            this.rbPurgeAll.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.rbPurgeAll.Location = new Point(30, 135);
            this.rbPurgeAll.Size = new Size(300, 25);

            this.cbPurgeAllDays.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbPurgeAllDays.Location = new Point(340, 135);
            this.cbPurgeAllDays.Size = new Size(130, 23);
            this.cbPurgeAllDays.Items.AddRange(new object[] { "30 Days", "60 Days", "90 Days" });
            this.cbPurgeAllDays.SelectedIndex = 1;

            this.btnExecutePurge.Text = "🗑 Purge Trace Logs Now";
            this.btnExecutePurge.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnExecutePurge.ForeColor = Color.FromArgb(220, 53, 69);
            this.btnExecutePurge.Location = new Point(30, 185);
            this.btnExecutePurge.Size = new Size(220, 36);

            this.pbPurge.Location = new Point(30, 235);
            this.pbPurge.Size = new Size(500, 20);
            this.pbPurge.Visible = false;

            this.lblPurgeStatus.Location = new Point(30, 260);
            this.lblPurgeStatus.Size = new Size(500, 20);
            this.lblPurgeStatus.Text = "Ready to purge.";

            this.pnlPurge.Controls.AddRange(new Control[] {
                this.lblPurgeHeader, this.lblPurgeDesc,
                this.rbPurgeSuccess, this.cbPurgeSuccessDays,
                this.rbPurgeAll, this.cbPurgeAllDays,
                this.btnExecutePurge, this.pbPurge, this.lblPurgeStatus
            });
            this.tpPurge.Controls.Add(this.pnlPurge);

            this.splitMain.Panel2.Controls.Add(this.tcDetails);

            // statusStrip
            this.statusStrip.Items.AddRange(new ToolStripItem[] { this.tslStatus, this.tspbProgress });
            this.statusStrip.Location = new Point(0, 700);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new Size(1280, 22);

            this.tslStatus.Text = "Ready. Connect to a Dataverse environment to view and profile plugin trace logs.";
            this.tslStatus.Spring = true;
            this.tslStatus.TextAlign = ContentAlignment.MiddleLeft;

            this.tspbProgress.Visible = false;
            this.tspbProgress.Size = new Size(120, 16);

            // Control assembly
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.toolStripMain);
            this.Controls.Add(this.statusStrip);
            this.Size = new Size(1280, 722);

            this.Load += new EventHandler(this.Control_Load);

            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).EndInit();
            this.tcDetails.ResumeLayout(false);
            this.tpWaterfall.ResumeLayout(false);
            this.tpMessageBlock.ResumeLayout(false);
            this.tpException.ResumeLayout(false);
            this.tpAnalytics.ResumeLayout(false);
            this.tpPurge.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
