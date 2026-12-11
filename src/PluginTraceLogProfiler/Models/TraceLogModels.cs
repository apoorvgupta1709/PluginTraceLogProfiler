using System;
using System.Collections.Generic;
using System.Linq;

namespace PluginTraceLogProfiler.Models
{
    public class PluginTraceLogItem
    {
        public Guid Id { get; set; }
        public Guid PluginStepId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public string ShortTypeName => TypeName.Contains(".") ? TypeName.Substring(TypeName.LastIndexOf('.') + 1) : TypeName;
        public string MessageName { get; set; } = string.Empty;
        public string PrimaryEntity { get; set; } = string.Empty;
        public int StageCode { get; set; }
        public string StageName
        {
            get
            {
                switch (StageCode)
                {
                    case 10: return "Pre-Validation (10)";
                    case 20: return "Pre-Operation (20)";
                    case 30: return "Main Operation (30)";
                    case 40: return "Post-Operation (40)";
                    case 50: return "Post-Operation (50)";
                    default: return StageCode > 0 ? $"Stage {StageCode}" : "Unspecified";
                }
            }
        }
        public int ModeCode { get; set; }
        public string ModeName => ModeCode == 0 ? "Synchronous" : "Asynchronous";
        public int Depth { get; set; }
        public int DurationMs { get; set; }
        public DateTime? StartTime { get; set; }
        public Guid CorrelationId { get; set; }
        public string MessageBlock { get; set; } = string.Empty;
        public string ExceptionDetails { get; set; } = string.Empty;
        public string Profile { get; set; } = string.Empty;
        public bool HasProfile => !string.IsNullOrWhiteSpace(Profile);
        public bool IsRecursiveLoop { get; set; }
        public int RepeatCountInTransaction { get; set; }
        public bool HasException => !string.IsNullOrWhiteSpace(ExceptionDetails);
        public bool IsSlow => DurationMs >= 2000;
        public int OperationTypeCode { get; set; }
        public string OperationTypeName => OperationTypeCode == 2 ? "Workflow Activity" : "Plugin";

        public string Status
        {
            get
            {
                if (HasException) return "❌ Exception";
                if (IsRecursiveLoop) return "🔁 Loop (Depth " + Depth + ")";
                if (IsSlow) return "⚠️ Slow (>2s)";
                return "✅ Success";
            }
        }
    }

    public class CorrelationTransactionGroup
    {
        public Guid CorrelationId { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int TotalDurationMs { get; set; }
        public int LogCount => Steps.Count;
        public bool HasException => Steps.Any(s => s.HasException);
        public bool HasSlowStep => Steps.Any(s => s.IsSlow);
        public int MaxDepth => Steps.Count > 0 ? Steps.Max(s => s.Depth) : 1;
        public bool HasHighRecursionRisk => MaxDepth >= 3 || Steps.GroupBy(s => s.TypeName + "|" + s.MessageName).Any(g => g.Count() >= 2);
        public string RecursionWarning
        {
            get
            {
                if (!HasHighRecursionRisk) return string.Empty;
                var repeated = Steps.GroupBy(s => s.ShortTypeName + " " + s.MessageName)
                                    .Where(g => g.Count() >= 2)
                                    .OrderByDescending(g => g.Count())
                                    .FirstOrDefault();

                if (repeated != null)
                {
                    return $"⚠️ High Recursion Risk: Max Depth = {MaxDepth} | '{repeated.Key}' executed {repeated.Count()}x in 1 transaction!";
                }
                return $"⚠️ High Recursion Risk: Execution reached Depth {MaxDepth} (Dataverse max is 16).";
            }
        }
        public List<PluginTraceLogItem> Steps { get; set; } = new List<PluginTraceLogItem>();

        public override string ToString()
        {
            return $"Correlation: {CorrelationId} ({Steps.Count} steps, {TotalDurationMs} ms, {(HasException ? "Failed" : "Success")})";
        }
    }

    public class RootCauseFixAdvice
    {
        public string Category { get; set; } = "General";
        public string Severity { get; set; } = "Warning";
        public string Summary { get; set; } = string.Empty;
        public List<string> ActionableFixSteps { get; set; } = new List<string>();
        public Dictionary<string, string> KeyParameters { get; set; } = new Dictionary<string, string>();
    }

    public enum DiffLineType
    {
        Unchanged,
        Added,
        Removed,
        Header
    }

    public class DiffLine
    {
        public string LineA { get; set; } = string.Empty;
        public string LineB { get; set; } = string.Empty;
        public DiffLineType Type { get; set; }
    }

    public class ExecutionComparisonResult
    {
        public PluginTraceLogItem ItemA { get; set; } = new PluginTraceLogItem();
        public PluginTraceLogItem ItemB { get; set; } = new PluginTraceLogItem();
        public int DurationDeltaMs => ItemB.DurationMs - ItemA.DurationMs;
        public double DurationDeltaPercent => ItemA.DurationMs > 0 ? ((ItemB.DurationMs - ItemA.DurationMs) / (double)ItemA.DurationMs) * 100 : 0;
        public List<DiffLine> DiffLines { get; set; } = new List<DiffLine>();
    }

    public class DecodedExceptionInfo
    {
        public string ExceptionType { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string FailingClass { get; set; } = string.Empty;
        public string FailingMethod { get; set; } = string.Empty;
        public string LineNumber { get; set; } = string.Empty;
        public string SourceFile { get; set; } = string.Empty;
        public List<string> StackFrames { get; set; } = new List<string>();
        public List<string> InnerExceptions { get; set; } = new List<string>();
        public string RawDetails { get; set; } = string.Empty;
    }

    public class TraceStatistics
    {
        public int TotalLogs { get; set; }
        public int ExceptionCount { get; set; }
        public int SlowCount { get; set; }
        public double AvgDurationMs { get; set; }
        public int P50DurationMs { get; set; }
        public int P95DurationMs { get; set; }
        public int P99DurationMs { get; set; }
        public long EstimatedStorageBytes { get; set; }

        public string FormattedStorageSize
        {
            get
            {
                if (EstimatedStorageBytes < 1024) return $"{EstimatedStorageBytes} B";
                if (EstimatedStorageBytes < 1024 * 1024) return $"{(EstimatedStorageBytes / 1024.0):F1} KB";
                return $"{(EstimatedStorageBytes / (1024.0 * 1024.0)):F2} MB";
            }
        }
    }

    public class AssemblyDropdownItem
    {
        public Guid AssemblyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;

        public override string ToString()
        {
            return AssemblyId == Guid.Empty ? Name : $"{Name} ({Version})";
        }
    }

    public class PluginTypeDropdownItem
    {
        public Guid TypeId { get; set; }
        public Guid AssemblyId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string FriendlyName { get; set; } = string.Empty;

        public override string ToString()
        {
            if (TypeId == Guid.Empty) return FullName;
            if (string.IsNullOrWhiteSpace(FriendlyName) ||
                string.Equals(FriendlyName, FullName, StringComparison.OrdinalIgnoreCase) ||
                Guid.TryParse(FriendlyName, out _))
            {
                return FullName;
            }
            return $"{FullName} ({FriendlyName})";
        }
    }

    public class StepDropdownItem
    {
        public Guid StepId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Stage { get; set; }
        public string MessageName { get; set; } = string.Empty;

        public override string ToString()
        {
            return StepId == Guid.Empty ? Name : $"{Name} ({MessageName} - Stage {Stage})";
        }
    }

    public class EntityDropdownItem
    {
        public string LogicalName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;

        public override string ToString()
        {
            if (string.IsNullOrEmpty(LogicalName) || LogicalName == "[All Entities]")
                return "[All Entities]";
            if (string.IsNullOrWhiteSpace(DisplayName) || string.Equals(DisplayName, LogicalName, StringComparison.OrdinalIgnoreCase))
                return LogicalName;
            return $"{DisplayName} ({LogicalName})";
        }
    }

    public class TraceQueryFilter
    {
        public DateTime? FromTime { get; set; }
        public DateTime? ToTime { get; set; }
        public string AssemblyFilter { get; set; } = string.Empty;
        public List<string> AssemblyTypeNames { get; set; } = new List<string>();
        public string TypeNameFilter { get; set; } = string.Empty;
        public string MessageNameFilter { get; set; } = string.Empty;
        public string PrimaryEntityFilter { get; set; } = string.Empty;
        public int? StageFilter { get; set; }
        public int? ModeFilter { get; set; }
        public string StatusFilter { get; set; } = "All"; // "All", "Exceptions Only", "Slow Only (>2s)", "Success Only"
        public string TextSearch { get; set; } = string.Empty;
        public bool UseRegex { get; set; }
        public int TopLimit { get; set; } = 500;
        public Guid? CorrelationIdFilter { get; set; }
    }
}
