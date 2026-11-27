using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using PluginTraceLogProfiler.Models;

namespace PluginTraceLogProfiler.UI
{
    public class WaterfallTimelinePanel : Panel
    {
        private CorrelationTransactionGroup? _currentGroup;
        private PluginTraceLogItem? _selectedStep;
        public event EventHandler<PluginTraceLogItem>? StepSelected;

        public WaterfallTimelinePanel()
        {
            this.DoubleBuffered = true;
            this.AutoScroll = true;
            this.BackColor = Color.FromArgb(248, 249, 250);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        }

        public void SetTransaction(CorrelationTransactionGroup? group)
        {
            _currentGroup = group;
            _selectedStep = group?.Steps.FirstOrDefault();
            UpdateScrollSize();
            this.Invalidate();
        }

        public void SelectStep(PluginTraceLogItem? step)
        {
            _selectedStep = step;
            this.Invalidate();
        }

        private void UpdateScrollSize()
        {
            if (_currentGroup == null || _currentGroup.Steps.Count == 0)
            {
                this.AutoScrollMinSize = new Size(0, 0);
                return;
            }

            int headerHeight = 45;
            int rowHeight = 36;
            int totalHeight = headerHeight + (_currentGroup.Steps.Count * rowHeight) + 30;
            int minWidth = Math.Max(800, this.ClientSize.Width);
            this.AutoScrollMinSize = new Size(minWidth, totalHeight);
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            UpdateScrollSize();
            this.Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (_currentGroup == null || _currentGroup.Steps.Count == 0) return;

            int headerHeight = 45;
            int rowHeight = 36;
            int adjustedY = e.Y - this.AutoScrollPosition.Y;

            if (adjustedY >= headerHeight)
            {
                int index = (adjustedY - headerHeight) / rowHeight;
                if (index >= 0 && index < _currentGroup.Steps.Count)
                {
                    _selectedStep = _currentGroup.Steps[index];
                    StepSelected?.Invoke(this, _selectedStep);
                    this.Invalidate();
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_currentGroup == null || _currentGroup.Steps.Count == 0)
            {
                using var brush = new SolidBrush(Color.FromArgb(120, 130, 145));
                using var font = new Font("Segoe UI", 10F, FontStyle.Italic);
                var text = "Select a log entry from the list above to view its end-to-end Transaction Waterfall Timeline.";
                var size = g.MeasureString(text, font);
                g.DrawString(text, font, brush, (this.ClientSize.Width - size.Width) / 2, (this.ClientSize.Height - size.Height) / 2);
                return;
            }

            int scrollX = this.AutoScrollPosition.X;
            int scrollY = this.AutoScrollPosition.Y;

            int leftMargin = 320; // Width of step name / stage label column
            int timelineWidth = Math.Max(400, this.ClientSize.Width - leftMargin - 50);
            int headerHeight = 45;
            int rowHeight = 36;

            var steps = _currentGroup.Steps;
            int totalMs = Math.Max(_currentGroup.TotalDurationMs, steps.Max(s => s.DurationMs));
            if (totalMs < 10) totalMs = 10;

            // 1. Draw Time Axis Header
            using (var headerBrush = new SolidBrush(Color.FromArgb(238, 242, 246)))
            {
                g.FillRectangle(headerBrush, 0, 0, this.ClientSize.Width, headerHeight);
            }

            using (var borderPen = new Pen(Color.FromArgb(220, 224, 230)))
            {
                g.DrawLine(borderPen, 0, headerHeight, this.ClientSize.Width, headerHeight);
                g.DrawLine(borderPen, leftMargin + scrollX, 0, leftMargin + scrollX, this.ClientSize.Height);
            }

            // Time labels in header
            using (var textBrush = new SolidBrush(Color.FromArgb(70, 80, 95)))
            using (var boldFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            using (var regFont = new Font("Segoe UI", 8.5F, FontStyle.Regular))
            {
                g.DrawString("STEP & STAGE DETAILS", boldFont, textBrush, 15, 14);

                // Draw tick marks across timeline
                int tickCount = 5;
                for (int i = 0; i <= tickCount; i++)
                {
                    float ratio = i / (float)tickCount;
                    int x = leftMargin + scrollX + (int)(ratio * timelineWidth);
                    int msAtTick = (int)(ratio * totalMs);

                    g.DrawString($"{msAtTick} ms", regFont, textBrush, x - 15, 14);

                    // Vertical grid line down the canvas
                    using (var gridPen = new Pen(Color.FromArgb(235, 238, 242)))
                    {
                        gridPen.DashStyle = DashStyle.Dash;
                        g.DrawLine(gridPen, x, headerHeight, x, this.ClientSize.Height);
                    }
                }
            }

            // 2. Draw Each Step Row
            DateTime baseStart = _currentGroup.StartTime ?? steps.First().StartTime ?? DateTime.Now;

            for (int i = 0; i < steps.Count; i++)
            {
                var step = steps[i];
                int y = headerHeight + (i * rowHeight) + scrollY;

                if (y + rowHeight < 0 || y > this.ClientSize.Height) continue; // Viewport clipping

                bool isSelected = (_selectedStep != null && _selectedStep.Id == step.Id);

                // Row background
                if (isSelected)
                {
                    using var selBrush = new SolidBrush(Color.FromArgb(224, 238, 255));
                    g.FillRectangle(selBrush, 0, y, this.ClientSize.Width, rowHeight);
                }
                else if (i % 2 == 1)
                {
                    using var altBrush = new SolidBrush(Color.FromArgb(253, 253, 254));
                    g.FillRectangle(altBrush, 0, y, this.ClientSize.Width, rowHeight);
                }

                // Row bottom separator
                using (var rowPen = new Pen(Color.FromArgb(240, 242, 245)))
                {
                    g.DrawLine(rowPen, 0, y + rowHeight, this.ClientSize.Width, y + rowHeight);
                }

                // Stage Color
                Color stageColor = GetStageColor(step.StageCode, step.HasException);

                // Stage Pill & Depth Indentation
                int indent = Math.Min(step.Depth * 12, 60);
                int pillX = 15 + indent;
                int pillY = y + 8;
                int pillWidth = 24;
                int pillHeight = 20;

                using (var pillBrush = new SolidBrush(stageColor))
                {
                    g.FillRectangle(pillBrush, pillX, pillY, pillWidth, pillHeight);
                }

                using (var whiteBrush = new SolidBrush(Color.White))
                using (var smallFont = new Font("Segoe UI", 7.5F, FontStyle.Bold))
                {
                    string stageTag = step.StageCode switch
                    {
                        10 => "10",
                        20 => "20",
                        30 => "30",
                        40 => "40",
                        _ => $"{step.StageCode}"
                    };
                    var sz = g.MeasureString(stageTag, smallFont);
                    g.DrawString(stageTag, smallFont, whiteBrush, pillX + (pillWidth - sz.Width) / 2, pillY + (pillHeight - sz.Height) / 2);
                }

                // Step Name & Details
                using (var nameBrush = new SolidBrush(step.HasException ? Color.FromArgb(200, 20, 20) : Color.FromArgb(30, 40, 55)))
                using (var subBrush = new SolidBrush(Color.FromArgb(120, 130, 145)))
                using (var nameFont = new Font("Segoe UI", 9F, FontStyle.Bold))
                using (var subFont = new Font("Segoe UI", 7.5F, FontStyle.Regular))
                {
                    string shortName = step.ShortTypeName;
                    if (shortName.Length > 24) shortName = shortName.Substring(0, 22) + "...";
                    g.DrawString(shortName, nameFont, nameBrush, pillX + pillWidth + 8, y + 5);

                    if (step.IsRecursiveLoop)
                    {
                        using var loopBrush = new SolidBrush(Color.FromArgb(217, 119, 6));
                        using var loopFont = new Font("Segoe UI", 7.5F, FontStyle.Bold);
                        string loopTag = step.RepeatCountInTransaction >= 2 ? $"🔁 x{step.RepeatCountInTransaction}" : $"🔁 Depth {step.Depth}";
                        var nameWidth = g.MeasureString(shortName, nameFont).Width;
                        g.DrawString(loopTag, loopFont, loopBrush, pillX + pillWidth + 12 + nameWidth, y + 5);
                    }

                    string subInfo = $"{step.MessageName} on {step.PrimaryEntity} | {step.DurationMs} ms | Depth: {step.Depth}";
                    g.DrawString(subInfo, subFont, subBrush, pillX + pillWidth + 8, y + 20);
                }

                // 3. Draw Waterfall Gantt Bar
                double stepOffsetMs = 0;
                if (step.StartTime.HasValue)
                {
                    stepOffsetMs = Math.Max(0, (step.StartTime.Value - baseStart).TotalMilliseconds);
                }

                float startRatio = (float)(stepOffsetMs / totalMs);
                float durRatio = (float)(Math.Max(5, step.DurationMs) / (double)totalMs);

                int barX = leftMargin + scrollX + (int)(startRatio * timelineWidth);
                int barWidth = Math.Max(8, (int)(durRatio * timelineWidth));
                int barY = y + 8;
                int barHeight = 20;

                // Clamp
                if (barX + barWidth > leftMargin + scrollX + timelineWidth)
                {
                    barWidth = Math.Max(8, (leftMargin + scrollX + timelineWidth) - barX);
                }

                // Fill bar
                using (var barBrush = new LinearGradientBrush(new Rectangle(barX, barY, Math.Max(barWidth, 10), barHeight), stageColor, ControlPaint.Dark(stageColor, 0.08f), LinearGradientMode.Vertical))
                {
                    FillRoundedRectangle(g, barBrush, new Rectangle(barX, barY, barWidth, barHeight), 4);
                }

                // Bar border
                using (var barPen = new Pen(ControlPaint.Dark(stageColor, 0.2f), 1f))
                {
                    DrawRoundedRectangle(g, barPen, new Rectangle(barX, barY, barWidth, barHeight), 4);
                }

                // Duration Text inside or beside bar
                using (var durBrush = new SolidBrush(barWidth > 55 ? Color.White : Color.FromArgb(60, 70, 80)))
                using (var durFont = new Font("Segoe UI", 8F, FontStyle.Bold))
                {
                    string durText = $"{step.DurationMs} ms";
                    var sz = g.MeasureString(durText, durFont);
                    if (barWidth > sz.Width + 10)
                    {
                        g.DrawString(durText, durFont, durBrush, barX + (barWidth - sz.Width) / 2, barY + (barHeight - sz.Height) / 2);
                    }
                    else
                    {
                        g.DrawString(durText, durFont, durBrush, barX + barWidth + 6, barY + (barHeight - sz.Height) / 2);
                    }
                }
            }
        }

        private Color GetStageColor(int stage, bool hasException)
        {
            if (hasException) return Color.FromArgb(220, 53, 69); // Red
            return stage switch
            {
                10 => Color.FromArgb(111, 66, 193),  // Purple (Pre-Validation)
                20 => Color.FromArgb(13, 110, 253),  // Blue (Pre-Operation)
                30 => Color.FromArgb(108, 117, 125), // Gray (Main Op)
                40 => Color.FromArgb(25, 135, 84),   // Green (Post-Operation)
                _ => Color.FromArgb(13, 202, 240)    // Cyan (Default)
            };
        }

        private static void FillRoundedRectangle(Graphics g, Brush brush, Rectangle rect, int radius)
        {
            using var path = CreateRoundedRectanglePath(rect, radius);
            g.FillPath(brush, path);
        }

        private static void DrawRoundedRectangle(Graphics g, Pen pen, Rectangle rect, int radius)
        {
            using var path = CreateRoundedRectanglePath(rect, radius);
            g.DrawPath(pen, path);
        }

        private static GraphicsPath CreateRoundedRectanglePath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int diameter = radius * 2;
            if (rect.Width < diameter || rect.Height < diameter)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
