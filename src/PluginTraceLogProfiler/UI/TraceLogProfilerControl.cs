using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using McTools.Xrm.Connection;
using Microsoft.Xrm.Sdk;
using PluginTraceLogProfiler.Models;
using PluginTraceLogProfiler.Services;
using XrmToolBox.Extensibility;
using XrmToolBox.Extensibility.Args;
using XrmToolBox.Extensibility.Interfaces;

namespace PluginTraceLogProfiler.UI
{
    public partial class TraceLogProfilerControl : PluginControlBase, IStatusBarMessenger, IGitHubPlugin, IPayPalPlugin
    {
        private List<PluginTraceLogItem> _currentLogs = new List<PluginTraceLogItem>();
        private List<CorrelationTransactionGroup> _transactionGroups = new List<CorrelationTransactionGroup>();
        private Dictionary<Guid, int> _stepStageMap = new Dictionary<Guid, int>();
        private List<PluginTypeDropdownItem> _allPluginTypes = new List<PluginTypeDropdownItem>();
        private PluginTraceLogItem? _selectedLog;
        private bool _isLoadingMetadata;
        private bool _isLiveStreaming;
        private bool _suppressTraceOptEvent;
        private bool _suppressFilterAutoQuery;
        private int _msgSearchIndex = 0;

        public string RepositoryName => "PluginTraceLogProfiler";
        public string UserName => "apoorvgupta1709";
        public string DonationDescription => "Support Plugin Trace Log Viewer & Profiler development";
        public string EmailAccount => "https://github.com/sponsors/apoorvgupta1709";

        public TraceLogProfilerControl()
        {
            InitializeComponent();
        }

        private void Control_Load(object sender, EventArgs e)
        {
            SetupGridColumns();
            SetupAnalyticsGrids();
            WireEvents();

            if (Service != null)
            {
                LoadMetadataAndInitialLogs();
            }
            else
            {
                SetStatusMessage("Ready. Please connect to a Microsoft Dataverse environment.");
            }
        }

        public override void UpdateConnection(IOrganizationService newService, ConnectionDetail detail, string actionName, object parameter)
        {
            base.UpdateConnection(newService, detail, actionName, parameter);
            if (newService != null)
            {
                LoadMetadataAndInitialLogs();
            }
        }

        private void SetupGridColumns()
        {
            dgvLogs.Columns.Clear();
            dgvLogs.AutoGenerateColumns = false;

            dgvLogs.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colStatus",
                HeaderText = "Status",
                DataPropertyName = "Status",
                Width = 110
            });

            dgvLogs.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTime",
                HeaderText = "Start Time (Local)",
                DataPropertyName = "StartTime",
                Width = 145,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm:ss" }
            });

            dgvLogs.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDuration",
                HeaderText = "Duration (ms)",
                DataPropertyName = "DurationMs",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
            });

            dgvLogs.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colType",
                HeaderText = "Plugin / Type Name",
                DataPropertyName = "ShortTypeName",
                Width = 240
            });

            dgvLogs.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMessage",
                HeaderText = "Message",
                DataPropertyName = "MessageName",
                Width = 100
            });

            dgvLogs.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colEntity",
                HeaderText = "Primary Entity",
                DataPropertyName = "PrimaryEntity",
                Width = 120
            });

            dgvLogs.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colStage",
                HeaderText = "Stage",
                DataPropertyName = "StageName",
                Width = 140
            });

            dgvLogs.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMode",
                HeaderText = "Mode",
                DataPropertyName = "ModeName",
                Width = 95
            });

            dgvLogs.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDepth",
                HeaderText = "Depth",
                DataPropertyName = "Depth",
                Width = 60,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvLogs.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCorrelation",
                HeaderText = "Correlation ID",
                DataPropertyName = "CorrelationId",
                Width = 220
            });

            dgvLogs.CellFormatting += DgvLogs_CellFormatting;
            dgvLogs.SelectionChanged += DgvLogs_SelectionChanged;
        }

        private void SetupAnalyticsGrids()
        {
            dgvPercentiles.Columns.Clear();
            dgvPercentiles.Columns.Add("Metric", "Metric");
            dgvPercentiles.Columns.Add("Duration", "Duration (ms)");
            dgvPercentiles.Columns.Add("TargetThreshold", "Dataverse Benchmark");
            dgvPercentiles.Columns.Add("Status", "Status");

            dgvPercentiles.Columns[0].Width = 120;
            dgvPercentiles.Columns[1].Width = 110;
            dgvPercentiles.Columns[2].Width = 150;
            dgvPercentiles.Columns[3].Width = 100;

            dgvSlowestSteps.Columns.Clear();
            dgvSlowestSteps.Columns.Add("Plugin", "Plugin Class");
            dgvSlowestSteps.Columns.Add("Message", "Message");
            dgvSlowestSteps.Columns.Add("Entity", "Entity");
            dgvSlowestSteps.Columns.Add("Duration", "Duration (ms)");
            dgvSlowestSteps.Columns.Add("Timestamp", "Executed At");

            dgvSlowestSteps.Columns[0].Width = 280;
            dgvSlowestSteps.Columns[1].Width = 110;
            dgvSlowestSteps.Columns[2].Width = 120;
            dgvSlowestSteps.Columns[3].Width = 110;
            dgvSlowestSteps.Columns[4].Width = 180;
        }

        private void DgvLogs_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvLogs.Rows.Count) return;
            var item = dgvLogs.Rows[e.RowIndex].DataBoundItem as PluginTraceLogItem;
            if (item == null) return;

            if (dgvLogs.Columns[e.ColumnIndex].Name == "colStatus")
            {
                if (item.HasException)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(220, 53, 69);
                    e.CellStyle.Font = new Font(dgvLogs.Font, FontStyle.Bold);
                }
                else if (item.IsRecursiveLoop)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                    e.CellStyle.Font = new Font(dgvLogs.Font, FontStyle.Bold);
                }
                else if (item.IsSlow)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(217, 119, 6);
                    e.CellStyle.Font = new Font(dgvLogs.Font, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.ForeColor = Color.FromArgb(25, 135, 84);
                }
            }
            else if (dgvLogs.Columns[e.ColumnIndex].Name == "colDuration")
            {
                if (item.DurationMs >= 2000)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(220, 53, 69);
                    e.CellStyle.Font = new Font(dgvLogs.Font, FontStyle.Bold);
                }
                else if (item.DurationMs >= 800)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(217, 119, 6);
                }
            }
            else if (dgvLogs.Columns[e.ColumnIndex].Name == "colDepth")
            {
                if (item.Depth >= 3)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                    e.CellStyle.Font = new Font(dgvLogs.Font, FontStyle.Bold);
                }
            }
        }

        private void WireEvents()
        {
            tsbQuery.Click += (s, e) => ExecuteQuery();
            tsbLiveStream.Click += (s, e) => ToggleLiveStream();
            tsbCorrelationFilter.Click += (s, e) => FilterByCurrentCorrelation();
            tsbClearFilters.Click += (s, e) => ResetFilters();
            tsbCompare.Click += (s, e) => OpenComparatorTab();
            tsbExportProfile.Click += (s, e) => ExportReplayProfile();
            btnExportProfileException.Click += (s, e) => ExportReplayProfile();
            tsbBulkPurge.Click += (s, e) => tcDetails.SelectedTab = tpPurge;
            tsbExportReport.Click += (s, e) => ExportAuditReport();
            tsbLinkedIn.Click += (s, e) =>
            {
                try
                {
                    Process.Start(new ProcessStartInfo("https://www.linkedin.com/in/apoorv-gupta-298825185/") { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to open LinkedIn profile: " + ex.Message, "LinkedIn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            tsbSponsor.Click += (s, e) => OpenSponsorPage();
            tsbClose.Click += (s, e) => CloseTool();

            btnRunCompare.Click += (s, e) => RunExecutionComparison();
            tscbTraceOpt.SelectedIndexChanged += (s, e) => HandleTraceOptChanged();

            cbAssemblies.SelectedIndexChanged += (s, e) =>
            {
                if (!_isLoadingMetadata && !_suppressFilterAutoQuery)
                {
                    FilterPluginTypesBySelectedAssembly();
                    ExecuteQuery();
                }
            };
            cbPluginTypes.SelectedIndexChanged += (s, e) =>
            {
                if (!_isLoadingMetadata && !_suppressFilterAutoQuery)
                {
                    ExecuteQuery();
                }
            };
            cbPluginTypes.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    ExecuteQuery();
                }
            };
            cbEntities.SelectedIndexChanged += (s, e) =>
            {
                if (!_isLoadingMetadata && !_suppressFilterAutoQuery)
                {
                    ExecuteQuery();
                }
            };
            cbEntities.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    ExecuteQuery();
                }
            };

            btnCopyCorrelation.Click += (s, e) => CopyToClipboard(lblWaterfallTitle.Tag?.ToString() ?? "");
            btnCopyMessage.Click += (s, e) => CopyToClipboard(rtbMessageBlock.Text);
            btnCopyException.Click += (s, e) => CopyToClipboard(rtbExceptionDetails.Text);
            btnFindNext.Click += (s, e) => FindInMessageBlock();
            txtMsgSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) FindInMessageBlock(); };

            pnlWaterfallCanvas.StepSelected += (s, step) =>
            {
                HighlightStepInGrid(step);
            };

            btnExecutePurge.Click += (s, e) => ExecutePurge();

            timerLiveStream.Tick += TimerLiveStream_Tick;
            tscbLiveInterval.SelectedIndexChanged += (s, e) => UpdateLiveStreamInterval();
        }

        private void LoadMetadataAndInitialLogs()
        {
            if (_isLoadingMetadata) return;
            _isLoadingMetadata = true;

            SetStatusMessage("Loading assemblies, plugin types, and trace metadata from Dataverse...");
            tspbProgress.Visible = true;

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Retrieving Dataverse plugin metadata...",
                Work = (worker, args) =>
                {
                    var meta = TraceLogService.RetrieveFilterMetadata(Service);
                    var filter = BuildFilterFromInputs();
                    var logs = TraceLogService.QueryTraceLogs(Service, filter, meta.StepStages);
                    int traceLevel = TraceLogService.GetOrganizationTraceLevel(Service);
                    args.Result = new Tuple<object, List<PluginTraceLogItem>, int>(meta, logs, traceLevel);
                },
                PostWorkCallBack = (args) =>
                {
                    _isLoadingMetadata = false;
                    tspbProgress.Visible = false;

                    if (args.Error != null)
                    {
                        MessageBox.Show($"Failed to retrieve plugin metadata: {args.Error.Message}", "Dataverse Query Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        SetStatusMessage("Error connecting to Dataverse.");
                        return;
                    }

                    if (args.Result is Tuple<object, List<PluginTraceLogItem>, int> res)
                    {
                        var (assemblies, types, steps, entities, stepStages) = ((List<AssemblyDropdownItem>, List<PluginTypeDropdownItem>, List<StepDropdownItem>, List<EntityDropdownItem>, Dictionary<Guid, int>))res.Item1;
                        _stepStageMap = stepStages ?? new Dictionary<Guid, int>();

                        _suppressFilterAutoQuery = true;
                        try
                        {
                            _allPluginTypes = types ?? new List<PluginTypeDropdownItem>();

                            cbAssemblies.Items.Clear();
                            foreach (var a in assemblies) cbAssemblies.Items.Add(a);
                            if (cbAssemblies.Items.Count > 0) cbAssemblies.SelectedIndex = 0;

                            cbPluginTypes.Items.Clear();
                            foreach (var t in _allPluginTypes) cbPluginTypes.Items.Add(t);
                            if (cbPluginTypes.Items.Count > 0) cbPluginTypes.SelectedIndex = 0;

                            cbEntities.Items.Clear();
                            foreach (var ent in entities) cbEntities.Items.Add(ent);
                            if (cbEntities.Items.Count > 0) cbEntities.SelectedIndex = 0;
                        }
                        finally
                        {
                            _suppressFilterAutoQuery = false;
                        }

                        // Org trace setting (0 = Off, 1 = Exception, 2 = All)
                        _suppressTraceOptEvent = true;
                        tscbTraceOpt.SelectedIndex = res.Item3 switch
                        {
                            2 => 0, // All
                            1 => 1, // Exception
                            _ => 2  // Off
                        };
                        _suppressTraceOptEvent = false;

                        UpdateLogsView(res.Item2);
                        SetStatusMessage($"Loaded {res.Item2.Count} trace logs.");
                    }
                }
            });
        }

        private void ExecuteQuery()
        {
            if (Service == null)
            {
                MessageBox.Show("Please connect to a Dataverse environment first.", "Not Connected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetStatusMessage("Querying Dataverse plugin trace logs...");
            tspbProgress.Visible = true;

            var filter = BuildFilterFromInputs();

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Querying Plugin Trace Logs...",
                Work = (worker, args) =>
                {
                    var logs = TraceLogService.QueryTraceLogs(Service, filter, _stepStageMap);
                    args.Result = logs;
                },
                PostWorkCallBack = (args) =>
                {
                    tspbProgress.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Error retrieving trace logs: {args.Error.Message}", "Trace Query Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        SetStatusMessage("Query failed.");
                        return;
                    }

                    if (args.Result is List<PluginTraceLogItem> logs)
                    {
                        UpdateLogsView(logs);
                        SetStatusMessage($"Query completed: {logs.Count} logs retrieved.");
                    }
                }
            });
        }

        private TraceQueryFilter BuildFilterFromInputs()
        {
            var filter = new TraceQueryFilter();

            // Time presets
            var preset = cbTimePreset.SelectedItem?.ToString() ?? "Last 24 Hours (Default)";
            var now = DateTime.UtcNow;

            switch (preset)
            {
                case "Last 15 Minutes":
                    filter.FromTime = now.AddMinutes(-15);
                    break;
                case "Last 1 Hour":
                    filter.FromTime = now.AddHours(-1);
                    break;
                case "Last 24 Hours (Default)":
                    filter.FromTime = now.AddDays(-1);
                    break;
                case "Today":
                    filter.FromTime = DateTime.UtcNow.Date;
                    break;
                case "Last 7 Days":
                    filter.FromTime = now.AddDays(-7);
                    break;
                case "All Logs (Top)":
                    filter.FromTime = null;
                    break;
            }

            // Assembly / Type
            filter.TypeNameFilter = ResolvePluginTypeFilter();
            if (string.IsNullOrEmpty(filter.TypeNameFilter) &&
                cbAssemblies.SelectedItem is AssemblyDropdownItem asmItem &&
                asmItem.AssemblyId != Guid.Empty)
            {
                filter.AssemblyFilter = asmItem.Name;
                filter.AssemblyTypeNames = _allPluginTypes
                    .Where(t => t.TypeId != Guid.Empty && t.AssemblyId == asmItem.AssemblyId && !string.IsNullOrWhiteSpace(t.FullName))
                    .Select(t => t.FullName)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }

            // Entity
            filter.PrimaryEntityFilter = ResolveEntityFilter();

            // Message
            var msg = cbMessages.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(msg) && msg != "[All Messages]")
            {
                filter.MessageNameFilter = msg;
            }

            // Stage
            var stageStr = cbStages.SelectedItem?.ToString() ?? "";
            if (stageStr.Contains("(10)")) filter.StageFilter = 10;
            else if (stageStr.Contains("(20)")) filter.StageFilter = 20;
            else if (stageStr.Contains("(30)")) filter.StageFilter = 30;
            else if (stageStr.Contains("(40)")) filter.StageFilter = 40;

            // Status filter
            var status = cbStatus.SelectedItem?.ToString() ?? "All Logs";
            if (status.Contains("Exceptions Only")) filter.StatusFilter = "Exceptions Only";
            else if (status.Contains("Slow Only")) filter.StatusFilter = "Slow Only (>2s)";
            else if (status.Contains("Success Only")) filter.StatusFilter = "Success Only";
            else filter.StatusFilter = "All";

            // Limit
            if (int.TryParse(cbTopLimit.SelectedItem?.ToString(), out int limit))
            {
                filter.TopLimit = limit;
            }

            // Search
            filter.TextSearch = txtSearch.Text.Trim();
            filter.UseRegex = chkRegex.Checked;

            return filter;
        }

        private void UpdateLogsView(List<PluginTraceLogItem> logs)
        {
            _currentLogs = logs ?? new List<PluginTraceLogItem>();
            _transactionGroups = TraceLogService.GroupByCorrelation(_currentLogs);

            dgvLogs.DataSource = null;
            dgvLogs.DataSource = _currentLogs;

            UpdateKpisAndAnalytics();

            if (_currentLogs.Count > 0)
            {
                dgvLogs.Rows[0].Selected = true;
                SelectLogRecord(_currentLogs[0]);
            }
            else
            {
                pnlWaterfallCanvas.SetTransaction(null);
                rtbMessageBlock.Clear();
                rtbExceptionDetails.Clear();
                lblExceptionType.Text = "No Logs";
                lblExceptionMessage.Text = "No trace records match the current filter.";
            }
        }

        private void UpdateKpisAndAnalytics()
        {
            var stats = TraceLogService.CalculateStatistics(_currentLogs);

            lblKpiTotalVal.Text = stats.TotalLogs.ToString("N0");
            lblKpiExceptionsVal.Text = stats.ExceptionCount.ToString("N0");

            int loopCount = _currentLogs.Count(l => l.IsRecursiveLoop);
            lblKpiLoopsVal.Text = loopCount.ToString("N0");

            lblKpiSlowVal.Text = stats.SlowCount.ToString("N0");
            lblKpiAvgLatencyVal.Text = $"{stats.AvgDurationMs:F0} ms (P95: {stats.P95DurationMs} ms)";
            lblKpiStorageVal.Text = stats.FormattedStorageSize;

            // Update Analytics Tab
            dgvPercentiles.Rows.Clear();
            dgvPercentiles.Rows.Add("Average (Mean)", $"{stats.AvgDurationMs:F1} ms", "< 1,000 ms", stats.AvgDurationMs < 1000 ? "✅ Normal" : "⚠️ High");
            dgvPercentiles.Rows.Add("P50 (Median)", $"{stats.P50DurationMs} ms", "< 500 ms", stats.P50DurationMs < 500 ? "✅ Fast" : "⚠️ Moderate");
            dgvPercentiles.Rows.Add("P95", $"{stats.P95DurationMs} ms", "< 2,000 ms", stats.P95DurationMs < 2000 ? "✅ Compliant" : "❌ Degraded");
            dgvPercentiles.Rows.Add("P99", $"{stats.P99DurationMs} ms", "< 5,000 ms", stats.P99DurationMs < 5000 ? "✅ Compliant" : "❌ Risk of Timeout");

            dgvSlowestSteps.Rows.Clear();
            var slowest = _currentLogs.OrderByDescending(l => l.DurationMs).Take(5);
            foreach (var s in slowest)
            {
                dgvSlowestSteps.Rows.Add(s.ShortTypeName, s.MessageName, s.PrimaryEntity, $"{s.DurationMs:N0} ms", s.StartTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "N/A");
            }
        }

        private void DgvLogs_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLogs.SelectedRows.Count == 0) return;
            var item = dgvLogs.SelectedRows[0].DataBoundItem as PluginTraceLogItem;
            if (item != null)
            {
                SelectLogRecord(item);
            }
        }

        private void SelectLogRecord(PluginTraceLogItem item)
        {
            _selectedLog = item;

            // 1. Waterfall timeline
            var group = _transactionGroups.FirstOrDefault(g => g.CorrelationId == item.CorrelationId);
            if (group == null)
            {
                group = new CorrelationTransactionGroup
                {
                    CorrelationId = item.CorrelationId,
                    StartTime = item.StartTime,
                    TotalDurationMs = item.DurationMs,
                    Steps = new List<PluginTraceLogItem> { item }
                };
            }

            lblWaterfallTitle.Text = $"Transaction Correlation: {item.CorrelationId}  |  {group.Steps.Count} Steps  |  Total: {group.TotalDurationMs} ms";
            lblWaterfallTitle.Tag = item.CorrelationId.ToString();

            if (group.HasHighRecursionRisk)
            {
                lblWaterfallRecursionBadge.Text = group.RecursionWarning;
                lblWaterfallRecursionBadge.Visible = true;
            }
            else
            {
                lblWaterfallRecursionBadge.Text = "";
                lblWaterfallRecursionBadge.Visible = false;
            }

            pnlWaterfallCanvas.SetTransaction(group);
            pnlWaterfallCanvas.SelectStep(item);

            // 2. Message Block with syntax coloring
            RenderMessageBlock(item.MessageBlock);

            // 3. Exception details & Root Cause Fix Advisor
            RenderExceptionDetails(item.ExceptionDetails);
        }

        private void RenderMessageBlock(string messageBlock)
        {
            rtbMessageBlock.Clear();
            _msgSearchIndex = 0;

            if (string.IsNullOrWhiteSpace(messageBlock))
            {
                rtbMessageBlock.SelectionColor = Color.FromArgb(140, 150, 160);
                rtbMessageBlock.AppendText("// No trace messages written by ITracingService.Trace() for this execution.");
                return;
            }

            rtbMessageBlock.SuspendLayout();
            rtbMessageBlock.Text = messageBlock;

            // Basic log level syntax highlighting
            HighlightWord("[DEBUG]", Color.FromArgb(108, 117, 125));
            HighlightWord("[INFO]", Color.FromArgb(13, 110, 253));
            HighlightWord("[WARN]", Color.FromArgb(217, 119, 6));
            HighlightWord("[ERROR]", Color.FromArgb(220, 53, 69));
            HighlightWord("EXCEPTION:", Color.FromArgb(220, 53, 69));

            rtbMessageBlock.SelectionStart = 0;
            rtbMessageBlock.SelectionLength = 0;
            rtbMessageBlock.ResumeLayout();
        }

        private void HighlightWord(string word, Color color)
        {
            int index = 0;
            while ((index = rtbMessageBlock.Find(word, index, RichTextBoxFinds.None)) != -1)
            {
                rtbMessageBlock.SelectionStart = index;
                rtbMessageBlock.SelectionLength = word.Length;
                rtbMessageBlock.SelectionColor = color;
                rtbMessageBlock.SelectionFont = new Font(rtbMessageBlock.Font, FontStyle.Bold);
                index += word.Length;
            }
        }

        private void RenderExceptionDetails(string rawException)
        {
            if (string.IsNullOrWhiteSpace(rawException))
            {
                pnlExceptionBanner.BackColor = Color.FromArgb(240, 253, 244);
                lblExceptionType.ForeColor = Color.FromArgb(22, 101, 52);
                lblExceptionType.Text = "✅ No Exception Thrown";
                lblExceptionMessage.Text = "This execution step completed without throwing unhandled exceptions.";
                lblFailingMethod.Text = "Failing Method: N/A";
                lblFailingLine.Text = "Source Line: N/A";

                lblAdvisorHeader.Text = "💡 Fix Advisor: Status Healthy";
                lblAdvisorHeader.ForeColor = Color.FromArgb(22, 101, 52);
                lblAdvisorSummary.Text = "Plugin execution completed successfully with no runtime errors.";
                rtbAdvisorSteps.Clear();
                rtbAdvisorSteps.AppendText("• No action required. Performance benchmark is healthy.");

                rtbExceptionDetails.Clear();
                rtbExceptionDetails.AppendText("// Execution Succeeded. No exception stack trace recorded.");
                return;
            }

            pnlExceptionBanner.BackColor = Color.FromArgb(254, 242, 242);
            lblExceptionType.ForeColor = Color.FromArgb(185, 28, 28);

            var decoded = TraceLogService.DecodeException(rawException);

            lblExceptionType.Text = string.IsNullOrEmpty(decoded.ExceptionType) ? "Exception" : decoded.ExceptionType;
            lblExceptionMessage.Text = string.IsNullOrEmpty(decoded.Message) ? "An error occurred during plugin execution." : decoded.Message;

            lblFailingMethod.Text = string.IsNullOrEmpty(decoded.FailingMethod) ? "Failing Method: Stack trace unmapped" : $"Failing: {decoded.FailingClass}.{decoded.FailingMethod}";
            lblFailingLine.Text = string.IsNullOrEmpty(decoded.LineNumber) ? "Source Line: Release binary" : $"Line: {decoded.LineNumber} ({Path.GetFileName(decoded.SourceFile)})";

            // Root Cause & Actionable Fix Advisor
            var advice = TraceLogService.AnalyzeRootCause(rawException, _selectedLog?.DurationMs ?? 0);
            lblAdvisorHeader.Text = $"💡 Instant Root Cause & Fix Advisor [{advice.Category} - {advice.Severity} Priority]:";
            lblAdvisorHeader.ForeColor = advice.Severity == "Critical" ? Color.FromArgb(185, 28, 28) : Color.FromArgb(180, 83, 9);
            lblAdvisorSummary.Text = advice.Summary;

            rtbAdvisorSteps.Clear();
            if (advice.ActionableFixSteps.Count > 0)
            {
                foreach (var step in advice.ActionableFixSteps)
                {
                    rtbAdvisorSteps.SelectionColor = Color.FromArgb(30, 41, 59);
                    rtbAdvisorSteps.SelectionFont = new Font("Segoe UI", 9F, FontStyle.Regular);
                    rtbAdvisorSteps.AppendText($"{step}\n");
                }
            }

            rtbExceptionDetails.Clear();
            var sb = new StringBuilder();
            sb.AppendLine("=== DEMANGLED EXCEPTION SUMMARY ===");
            sb.AppendLine($"Exception Type: {decoded.ExceptionType}");
            sb.AppendLine($"Error Message:  {decoded.Message}");
            if (!string.IsNullOrEmpty(decoded.FailingMethod))
            {
                sb.AppendLine($"Failing Method: {decoded.FailingClass}.{decoded.FailingMethod}");
                sb.AppendLine($"Source Location:{decoded.SourceFile}:line {decoded.LineNumber}");
            }
            sb.AppendLine();
            sb.AppendLine("=== RAW CALL STACK & TRACE ===");
            sb.AppendLine(rawException);

            rtbExceptionDetails.Text = sb.ToString();

            // Highlight stack frames
            HighlightWord(decoded.ExceptionType, Color.FromArgb(185, 28, 28));
        }

        private void HighlightStepInGrid(PluginTraceLogItem step)
        {
            if (step == null) return;
            foreach (DataGridViewRow row in dgvLogs.Rows)
            {
                if (row.DataBoundItem is PluginTraceLogItem log && log.Id == step.Id)
                {
                    row.Selected = true;
                    dgvLogs.FirstDisplayedScrollingRowIndex = row.Index;
                    break;
                }
            }
        }

        private void FindInMessageBlock()
        {
            var search = txtMsgSearch.Text;
            if (string.IsNullOrEmpty(search)) return;

            int index = rtbMessageBlock.Find(search, _msgSearchIndex, RichTextBoxFinds.None);
            if (index != -1)
            {
                rtbMessageBlock.Select(index, search.Length);
                rtbMessageBlock.ScrollToCaret();
                _msgSearchIndex = index + search.Length;
            }
            else
            {
                // Wrap around to start
                _msgSearchIndex = 0;
                index = rtbMessageBlock.Find(search, 0, RichTextBoxFinds.None);
                if (index != -1)
                {
                    rtbMessageBlock.Select(index, search.Length);
                    rtbMessageBlock.ScrollToCaret();
                    _msgSearchIndex = index + search.Length;
                }
                else
                {
                    MessageBox.Show($"'{search}' was not found in this trace message.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void ToggleLiveStream()
        {
            _isLiveStreaming = !_isLiveStreaming;

            if (_isLiveStreaming)
            {
                tsbLiveStream.Text = "🟢 Live Streaming: ACTIVE";
                tsbLiveStream.ForeColor = Color.FromArgb(25, 135, 84);
                UpdateLiveStreamInterval();
                timerLiveStream.Start();
                SetStatusMessage("Live streaming trace logs activated.");
            }
            else
            {
                timerLiveStream.Stop();
                tsbLiveStream.Text = "🔴 Live Stream: OFF";
                tsbLiveStream.ForeColor = Color.Black;
                SetStatusMessage("Live streaming stopped.");
            }
        }

        private void UpdateLiveStreamInterval()
        {
            var selected = tscbLiveInterval.SelectedItem?.ToString() ?? "Interval: 3s";
            if (selected.Contains("2s")) timerLiveStream.Interval = 2000;
            else if (selected.Contains("5s")) timerLiveStream.Interval = 5000;
            else if (selected.Contains("10s")) timerLiveStream.Interval = 10000;
            else timerLiveStream.Interval = 3000;
        }

        private void TimerLiveStream_Tick(object sender, EventArgs e)
        {
            if (Service == null || _isLoadingMetadata) return;

            // Background fetch latest logs without blocking UI
            var filter = BuildFilterFromInputs();
            filter.TopLimit = 100;
            // Fetch within last 5 minutes to stay real-time
            filter.FromTime = DateTime.UtcNow.AddMinutes(-5);

            WorkAsync(new WorkAsyncInfo
            {
                Work = (worker, args) =>
                {
                    args.Result = TraceLogService.QueryTraceLogs(Service, filter, _stepStageMap);
                },
                PostWorkCallBack = (args) =>
                {
                    if (args.Error == null && args.Result is List<PluginTraceLogItem> newLogs)
                    {
                        var existingIds = new HashSet<Guid>(_currentLogs.Select(l => l.Id));
                        var freshLogs = newLogs.Where(l => !existingIds.Contains(l.Id)).ToList();

                        if (freshLogs.Count > 0)
                        {
                            _currentLogs.InsertRange(0, freshLogs);
                            UpdateLogsView(_currentLogs);
                            SetStatusMessage($"⚡ Live Stream: +{freshLogs.Count} new trace log(s) captured at {DateTime.Now:HH:mm:ss}!");
                        }
                    }
                }
            });
        }

        private void FilterByCurrentCorrelation()
        {
            if (_selectedLog == null || _selectedLog.CorrelationId == Guid.Empty)
            {
                MessageBox.Show("Please select a log entry first to filter by its Correlation ID.", "No Correlation Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var corrId = _selectedLog.CorrelationId;
            var filter = new TraceQueryFilter
            {
                CorrelationIdFilter = corrId,
                TopLimit = 500
            };

            SetStatusMessage($"Filtering trace logs by Correlation ID: {corrId}...");
            tspbProgress.Visible = true;

            WorkAsync(new WorkAsyncInfo
            {
                Message = $"Filtering correlation {corrId}...",
                Work = (worker, args) =>
                {
                    args.Result = TraceLogService.QueryTraceLogs(Service, filter, _stepStageMap);
                },
                PostWorkCallBack = (args) =>
                {
                    tspbProgress.Visible = false;
                    if (args.Result is List<PluginTraceLogItem> logs)
                    {
                        UpdateLogsView(logs);
                        SetStatusMessage($"Showing {logs.Count} steps in transaction correlation {corrId}.");
                    }
                }
            });
        }

        private void FilterPluginTypesBySelectedAssembly()
        {
            _suppressFilterAutoQuery = true;
            try
            {
                Guid selectedAsmId = Guid.Empty;
                if (cbAssemblies.SelectedItem is AssemblyDropdownItem asm)
                {
                    selectedAsmId = asm.AssemblyId;
                }

                cbPluginTypes.Items.Clear();
                foreach (var t in _allPluginTypes)
                {
                    if (t.TypeId == Guid.Empty || selectedAsmId == Guid.Empty || t.AssemblyId == selectedAsmId)
                    {
                        cbPluginTypes.Items.Add(t);
                    }
                }
                if (cbPluginTypes.Items.Count > 0) cbPluginTypes.SelectedIndex = 0;
            }
            finally
            {
                _suppressFilterAutoQuery = false;
            }
        }

        private string ResolvePluginTypeFilter()
        {
            if (cbPluginTypes.SelectedItem is PluginTypeDropdownItem pType)
            {
                return pType.TypeId == Guid.Empty ? string.Empty : pType.FullName;
            }

            var rawText = cbPluginTypes.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(rawText) || string.Equals(rawText, "[All Plugin Types]", StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            foreach (var item in cbPluginTypes.Items)
            {
                if (item is PluginTypeDropdownItem candidate && candidate.TypeId != Guid.Empty)
                {
                    if (string.Equals(candidate.ToString(), rawText, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(candidate.FullName, rawText, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(candidate.FriendlyName, rawText, StringComparison.OrdinalIgnoreCase))
                    {
                        return candidate.FullName;
                    }
                }
            }

            int openBracket = rawText.LastIndexOf('[');
            int closeBracket = rawText.LastIndexOf(']');
            if (openBracket >= 0 && closeBracket > openBracket)
            {
                return rawText.Substring(openBracket + 1, closeBracket - openBracket - 1).Trim();
            }

            int openParen = rawText.LastIndexOf('(');
            int closeParen = rawText.LastIndexOf(')');
            if (openParen >= 0 && closeParen > openParen)
            {
                return rawText.Substring(0, openParen).Trim();
            }

            return rawText;
        }

        private string ResolveEntityFilter()
        {
            if (cbEntities.SelectedItem is EntityDropdownItem ent)
            {
                return ent.LogicalName ?? string.Empty;
            }

            var rawText = cbEntities.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(rawText) || string.Equals(rawText, "[All Entities]", StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            foreach (var item in cbEntities.Items)
            {
                if (item is EntityDropdownItem candidate)
                {
                    if (string.Equals(candidate.ToString(), rawText, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(candidate.LogicalName, rawText, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(candidate.DisplayName, rawText, StringComparison.OrdinalIgnoreCase))
                    {
                        return candidate.LogicalName;
                    }
                }
            }

            int openParen = rawText.LastIndexOf('(');
            int closeParen = rawText.LastIndexOf(')');
            if (openParen >= 0 && closeParen > openParen)
            {
                return rawText.Substring(openParen + 1, closeParen - openParen - 1).Trim().ToLowerInvariant();
            }

            return rawText.ToLowerInvariant();
        }

        private void ResetFilters()
        {
            _suppressFilterAutoQuery = true;
            try
            {
                cbTimePreset.SelectedIndex = 2; // Last 24 Hours
                if (cbAssemblies.Items.Count > 0) cbAssemblies.SelectedIndex = 0;
                FilterPluginTypesBySelectedAssembly();
                if (cbEntities.Items.Count > 0) cbEntities.SelectedIndex = 0;
                cbMessages.SelectedIndex = 0;
                cbStages.SelectedIndex = 0;
                cbStatus.SelectedIndex = 0;
                cbTopLimit.SelectedIndex = 2; // 500
                txtSearch.Clear();
                chkRegex.Checked = false;
            }
            finally
            {
                _suppressFilterAutoQuery = false;
            }

            ExecuteQuery();
        }

        private void ExecutePurge()
        {
            if (Service == null)
            {
                MessageBox.Show("Please connect to Dataverse first.", "Not Connected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool onlySuccess = rbPurgeSuccess.Checked;
            string daysStr = onlySuccess ? cbPurgeSuccessDays.SelectedItem?.ToString() ?? "14 Days" : cbPurgeAllDays.SelectedItem?.ToString() ?? "60 Days";
            int days = int.Parse(daysStr.Split(' ')[0]);

            var cutoff = DateTime.UtcNow.AddDays(-days);

            var confirmMsg = onlySuccess 
                ? $"Are you sure you want to purge all SUCCESSFUL plugin trace logs older than {days} days (before {cutoff:yyyy-MM-dd})?\n\nError/exception logs will be preserved."
                : $"WARNING: Are you sure you want to purge ALL plugin trace logs (including errors and exceptions) older than {days} days (before {cutoff:yyyy-MM-dd})?";

            var dr = MessageBox.Show(confirmMsg, "Confirm Dataverse Storage Cleanup", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr != DialogResult.Yes) return;

            btnExecutePurge.Enabled = false;
            pbPurge.Visible = true;
            pbPurge.Value = 10;
            lblPurgeStatus.Text = "Initiating bulk purge request...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Purging trace logs...",
                Work = (worker, args) =>
                {
                    int deleted = TraceLogService.PurgeTraceLogs(Service, cutoff, onlySuccess, (statusText, pct) =>
                    {
                        worker.ReportProgress(pct, statusText);
                    });
                    args.Result = deleted;
                },
                ProgressChanged = (args) =>
                {
                    pbPurge.Value = Math.Min(100, Math.Max(0, args.ProgressPercentage));
                    lblPurgeStatus.Text = args.UserState?.ToString() ?? "Processing...";
                },
                PostWorkCallBack = (args) =>
                {
                    btnExecutePurge.Enabled = true;
                    pbPurge.Visible = false;

                    if (args.Error != null)
                    {
                        MessageBox.Show($"Purge failed: {args.Error.Message}", "Cleanup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        lblPurgeStatus.Text = "Cleanup operation failed.";
                    }
                    else
                    {
                        int deleted = (int)(args.Result ?? 0);
                        MessageBox.Show($"Bulk purge complete! Successfully removed {deleted} trace logs.", "Storage Purge Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        lblPurgeStatus.Text = $"Completed: {deleted} trace logs purged successfully.";
                        ExecuteQuery(); // Refresh list
                    }
                }
            });
        }

        private void ExportAuditReport()
        {
            if (_currentLogs.Count == 0)
            {
                MessageBox.Show("There are no trace logs in the current view to export.", "Empty Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV Audit Report (*.csv)|*.csv|JSON Dump (*.json)|*.json",
                FileName = $"PluginTraceLogs_Export_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    if (sfd.FilterIndex == 2)
                    {
                        var json = Newtonsoft.Json.JsonConvert.SerializeObject(_currentLogs, Newtonsoft.Json.Formatting.Indented);
                        File.WriteAllText(sfd.FileName, json);
                    }
                    else
                    {
                        var sb = new StringBuilder();
                        sb.AppendLine("Id,Timestamp,DurationMs,TypeName,Message,PrimaryEntity,Stage,Mode,Depth,CorrelationId,HasException,Status");
                        foreach (var l in _currentLogs)
                        {
                            sb.AppendLine($"\"{l.Id}\",\"{l.StartTime:yyyy-MM-dd HH:mm:ss}\",{l.DurationMs},\"{EscapeCsv(l.TypeName)}\",\"{EscapeCsv(l.MessageName)}\",\"{EscapeCsv(l.PrimaryEntity)}\",\"{EscapeCsv(l.StageName)}\",\"{EscapeCsv(l.ModeName)}\",{l.Depth},\"{l.CorrelationId}\",{l.HasException},\"{EscapeCsv(l.Status)}\"");
                        }
                        File.WriteAllText(sfd.FileName, sb.ToString());
                    }

                    MessageBox.Show($"Audit report successfully exported to:\n{sfd.FileName}", "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to export file: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string EscapeCsv(string val) => (val ?? "").Replace("\"", "\"\"");

        private void CopyToClipboard(string text)
        {
            if (!string.IsNullOrEmpty(text))
            {
                Clipboard.SetText(text);
                SetStatusMessage("Copied to clipboard!");
            }
        }

        private void OpenSponsorPage()
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://github.com/sponsors/apoorvgupta1709",
                UseShellExecute = true
            });
        }

        public event EventHandler<StatusBarMessageEventArgs>? SendMessageToStatusBar;

        private void SetStatusMessage(string message)
        {
            tslStatus.Text = message;
            SendMessageToStatusBar?.Invoke(this, new StatusBarMessageEventArgs(message));
        }

        private void OpenComparatorTab()
        {
            tcDetails.SelectedTab = tpCompare;
            PopulateComparatorDropdowns();
        }

        private void PopulateComparatorDropdowns()
        {
            cbCompareA.Items.Clear();
            cbCompareB.Items.Clear();

            foreach (var log in _currentLogs)
            {
                string label = $"{log.StartTime:HH:mm:ss} - {log.ShortTypeName} ({log.MessageName} on {log.PrimaryEntity}) - {log.DurationMs}ms {(log.HasException ? "[FAIL]" : "")}";
                cbCompareA.Items.Add(new KeyValuePair<string, PluginTraceLogItem>(label, log));
                cbCompareB.Items.Add(new KeyValuePair<string, PluginTraceLogItem>(label, log));
            }

            cbCompareA.DisplayMember = "Key";
            cbCompareA.ValueMember = "Value";
            cbCompareB.DisplayMember = "Key";
            cbCompareB.ValueMember = "Value";

            if (cbCompareA.Items.Count > 0) cbCompareA.SelectedIndex = 0;
            if (cbCompareB.Items.Count > 1) cbCompareB.SelectedIndex = 1;
            else if (cbCompareB.Items.Count > 0) cbCompareB.SelectedIndex = 0;
        }

        private void RunExecutionComparison()
        {
            if (cbCompareA.SelectedItem is KeyValuePair<string, PluginTraceLogItem> pairA &&
                cbCompareB.SelectedItem is KeyValuePair<string, PluginTraceLogItem> pairB)
            {
                var logA = pairA.Value;
                var logB = pairB.Value;
                var comp = TraceLogService.CompareExecutions(logA, logB);

                int deltaMs = comp.DurationDeltaMs;
                string sign = deltaMs >= 0 ? "+" : "";
                lblCompareDelta.Text = $"Duration Delta: {sign}{deltaMs:N0} ms ({sign}{comp.DurationDeltaPercent:F1}%)";
                lblCompareDelta.ForeColor = deltaMs > 500 ? Color.FromArgb(220, 53, 69) : Color.FromArgb(25, 135, 84);

                lblCompareDetails.Text = $"Run A: {logA.DurationMs} ms | Run B: {logB.DurationMs} ms | Stage: {logA.StageName} -> {logB.StageName} | Depth: {logA.Depth} -> {logB.Depth}";

                lblTitleA.Text = $"Run A (Baseline): {logA.ShortTypeName} - {logA.DurationMs} ms ({logA.Status})";
                lblTitleB.Text = $"Run B (Target): {logB.ShortTypeName} - {logB.DurationMs} ms ({logB.Status})";

                rtbCompareA.Text = logA.MessageBlock;
                rtbCompareB.Text = logB.MessageBlock;

                HighlightWordInRichText(rtbCompareA, "[ERROR]", Color.Red);
                HighlightWordInRichText(rtbCompareB, "[ERROR]", Color.Red);
                HighlightWordInRichText(rtbCompareA, "[WARN]", Color.DarkOrange);
                HighlightWordInRichText(rtbCompareB, "[WARN]", Color.DarkOrange);
            }
        }

        private void HighlightWordInRichText(RichTextBox rtb, string word, Color color)
        {
            int index = 0;
            while ((index = rtb.Find(word, index, RichTextBoxFinds.None)) != -1)
            {
                rtb.SelectionStart = index;
                rtb.SelectionLength = word.Length;
                rtb.SelectionColor = color;
                rtb.SelectionFont = new Font(rtb.Font, FontStyle.Bold);
                index += word.Length;
            }
        }

        private void ExportReplayProfile()
        {
            if (_selectedLog == null)
            {
                MessageBox.Show("Please select a plugin trace log entry first to export its replay profile.", "No Log Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Profiler XML File (*.xml)|*.xml|JSON Diagnostic Context (*.json)|*.json",
                FileName = $"PluginProfile_{_selectedLog.ShortTypeName}_{DateTime.Now:yyyyMMdd_HHmmss}.xml"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    if (_selectedLog.HasProfile)
                    {
                        File.WriteAllText(sfd.FileName, _selectedLog.Profile);
                        MessageBox.Show($"Profiler replay profile exported successfully to:\n{sfd.FileName}\n\nYou can load this file directly in the Plugin Registration Tool (Debug -> Replay Execution Profile) or Visual Studio Plugin Profiler to hit live breakpoints!", "Profile Exported", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        var sb = new StringBuilder();
                        sb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
                        sb.AppendLine("<PluginExecutionContext>");
                        sb.AppendLine($"  <PluginType>{_selectedLog.TypeName}</PluginType>");
                        sb.AppendLine($"  <PrimaryEntity>{_selectedLog.PrimaryEntity}</PrimaryEntity>");
                        sb.AppendLine($"  <MessageName>{_selectedLog.MessageName}</MessageName>");
                        sb.AppendLine($"  <Stage>{_selectedLog.StageCode}</Stage>");
                        sb.AppendLine($"  <Mode>{_selectedLog.ModeCode}</Mode>");
                        sb.AppendLine($"  <Depth>{_selectedLog.Depth}</Depth>");
                        sb.AppendLine($"  <DurationMs>{_selectedLog.DurationMs}</DurationMs>");
                        sb.AppendLine($"  <CorrelationId>{_selectedLog.CorrelationId}</CorrelationId>");
                        sb.AppendLine($"  <ExecutedAt>{_selectedLog.StartTime:O}</ExecutedAt>");
                        sb.AppendLine($"  <ExceptionDetails><![CDATA[{_selectedLog.ExceptionDetails}]]></ExceptionDetails>");
                        sb.AppendLine($"  <MessageBlock><![CDATA[{_selectedLog.MessageBlock}]]></MessageBlock>");
                        sb.AppendLine("</PluginExecutionContext>");

                        File.WriteAllText(sfd.FileName, sb.ToString());
                        MessageBox.Show($"Diagnostic Replay Profile exported successfully to:\n{sfd.FileName}\n\nNote: Live PRT binary profile was not captured for this execution (profiler was not attached during run). The exported file contains complete reproduction context, parameters, and trace logs.", "Diagnostic Context Exported", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to export profile: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void HandleTraceOptChanged()
        {
            if (_suppressTraceOptEvent || Service == null) return;

            int selectedLevel = tscbTraceOpt.SelectedIndex switch
            {
                0 => 2, // All
                1 => 1, // Exception only
                _ => 0  // Off
            };

            string levelName = selectedLevel switch
            {
                2 => "All (Everything Logged)",
                1 => "Exceptions Only",
                _ => "Off (Disabled)"
            };

            SetStatusMessage($"Updating Dataverse Plugin Tracing setting to: {levelName}...");

            WorkAsync(new WorkAsyncInfo
            {
                Message = $"Updating Org Trace Setting to {levelName}...",
                Work = (worker, args) =>
                {
                    TraceLogService.SetOrganizationTraceLevel(Service, selectedLevel);
                },
                PostWorkCallBack = (args) =>
                {
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Failed to update trace setting: {args.Error.Message}", "Permission / Setting Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        SetStatusMessage("Failed to update org trace setting.");
                    }
                    else
                    {
                        SetStatusMessage($"Dataverse Plugin Tracing level updated to: {levelName} successfully.");
                    }
                }
            });
        }
    }
}
