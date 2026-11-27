using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Metadata;
using Microsoft.Xrm.Sdk.Query;
using PluginTraceLogProfiler.Models;

namespace PluginTraceLogProfiler.Services
{
    public class TraceLogService
    {
        public static (List<AssemblyDropdownItem> Assemblies, List<PluginTypeDropdownItem> Types, List<StepDropdownItem> Steps, List<EntityDropdownItem> Entities, Dictionary<Guid, int> StepStages) 
            RetrieveFilterMetadata(IOrganizationService service)
        {
            var assemblies = new List<AssemblyDropdownItem>
            {
                new AssemblyDropdownItem { AssemblyId = Guid.Empty, Name = "[All Assemblies]" }
            };

            var types = new List<PluginTypeDropdownItem>
            {
                new PluginTypeDropdownItem { TypeId = Guid.Empty, FullName = "[All Plugin Types]" }
            };

            var steps = new List<StepDropdownItem>
            {
                new StepDropdownItem { StepId = Guid.Empty, Name = "[All Execution Steps]" }
            };

            var entities = new List<EntityDropdownItem>
            {
                new EntityDropdownItem { LogicalName = "", DisplayName = "[All Entities]" }
            };

            var stepStageMap = new Dictionary<Guid, int>();

            try
            {
                // Query plugin assemblies
                var queryAssembly = new QueryExpression("pluginassembly")
                {
                    ColumnSet = new ColumnSet("pluginassemblyid", "name", "version"),
                    Orders = { new OrderExpression("name", OrderType.Ascending) }
                };
                var assemblyResults = service.RetrieveMultiple(queryAssembly);
                foreach (var a in assemblyResults.Entities)
                {
                    assemblies.Add(new AssemblyDropdownItem
                    {
                        AssemblyId = a.Id,
                        Name = a.GetAttributeValue<string>("name") ?? "Unknown",
                        Version = a.GetAttributeValue<string>("version") ?? "1.0.0.0"
                    });
                }
            }
            catch { }

            try
            {
                // Query plugin types
                var queryType = new QueryExpression("plugintype")
                {
                    ColumnSet = new ColumnSet("plugintypeid", "typename", "friendlyname", "pluginassemblyid"),
                    Orders = { new OrderExpression("typename", OrderType.Ascending) }
                };
                var typeResults = service.RetrieveMultiple(queryType);
                foreach (var t in typeResults.Entities)
                {
                    types.Add(new PluginTypeDropdownItem
                    {
                        TypeId = t.Id,
                        FullName = t.GetAttributeValue<string>("typename") ?? "Unknown",
                        FriendlyName = t.GetAttributeValue<string>("friendlyname") ?? ""
                    });
                }
            }
            catch { }

            try
            {
                // Query sdk message processing steps
                var queryStep = new QueryExpression("sdkmessageprocessingstep")
                {
                    ColumnSet = new ColumnSet("sdkmessageprocessingstepid", "name", "stage", "mode", "sdkmessageid"),
                    Orders = { new OrderExpression("name", OrderType.Ascending) }
                };
                var stepResults = service.RetrieveMultiple(queryStep);
                foreach (var s in stepResults.Entities)
                {
                    var stage = s.Contains("stage") && s["stage"] is OptionSetValue opt ? opt.Value : 0;
                    stepStageMap[s.Id] = stage;
                    var msgRef = s.GetAttributeValue<EntityReference>("sdkmessageid");
                    steps.Add(new StepDropdownItem
                    {
                        StepId = s.Id,
                        Name = s.GetAttributeValue<string>("name") ?? "Step",
                        Stage = stage,
                        MessageName = msgRef?.Name ?? ""
                    });
                }
            }
            catch { }

            try
            {
                // Query distinct primary entities from plugintracelog or common entities
                var queryLogEntities = new QueryExpression("plugintracelog")
                {
                    ColumnSet = new ColumnSet("primaryentity"),
                    TopCount = 200,
                    Distinct = true
                };
                var distinctEntities = service.RetrieveMultiple(queryLogEntities);
                var entitySet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (var log in distinctEntities.Entities)
                {
                    var ent = log.GetAttributeValue<string>("primaryentity");
                    if (!string.IsNullOrWhiteSpace(ent) && entitySet.Add(ent))
                    {
                        entities.Add(new EntityDropdownItem { LogicalName = ent, DisplayName = ent });
                    }
                }

                // Add standard CRM entities if not already present
                var standardEntities = new[] { "account", "contact", "lead", "opportunity", "incident", "task", "email", "phonecall", "appointment", "systemuser" };
                foreach (var se in standardEntities)
                {
                    if (entitySet.Add(se))
                    {
                        entities.Add(new EntityDropdownItem { LogicalName = se, DisplayName = se });
                    }
                }
            }
            catch { }

            return (assemblies, types, steps, entities.OrderBy(e => e.LogicalName).ToList(), stepStageMap);
        }

        public static List<PluginTraceLogItem> QueryTraceLogs(IOrganizationService service, TraceQueryFilter filter, Dictionary<Guid, int>? stepStageMap = null)
        {
            var query = new QueryExpression("plugintracelog")
            {
                ColumnSet = new ColumnSet(
                    "plugintracelogid",
                    "typename",
                    "messagename",
                    "primaryentity",
                    "pluginstepid",
                    "mode",
                    "depth",
                    "performanceexecutionduration",
                    "performanceexecutionstarttime",
                    "correlationid",
                    "messageblock",
                    "exceptiondetails",
                    "operationtype"
                ),
                TopCount = filter.TopLimit > 0 ? filter.TopLimit : 500
            };

            query.Orders.Add(new OrderExpression("performanceexecutionstarttime", OrderType.Descending));

            if (filter.FromTime.HasValue)
            {
                query.Criteria.AddCondition("performanceexecutionstarttime", ConditionOperator.GreaterEqual, filter.FromTime.Value);
            }

            if (filter.ToTime.HasValue)
            {
                query.Criteria.AddCondition("performanceexecutionstarttime", ConditionOperator.LessEqual, filter.ToTime.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.TypeNameFilter) && filter.TypeNameFilter != "[All Plugin Types]")
            {
                query.Criteria.AddCondition("typename", ConditionOperator.Equal, filter.TypeNameFilter);
            }

            if (!string.IsNullOrWhiteSpace(filter.PrimaryEntityFilter) && filter.PrimaryEntityFilter != "[All Entities]")
            {
                query.Criteria.AddCondition("primaryentity", ConditionOperator.Equal, filter.PrimaryEntityFilter);
            }

            if (!string.IsNullOrWhiteSpace(filter.MessageNameFilter) && filter.MessageNameFilter != "[All Messages]")
            {
                query.Criteria.AddCondition("messagename", ConditionOperator.Equal, filter.MessageNameFilter);
            }

            if (filter.ModeFilter.HasValue && filter.ModeFilter.Value >= 0)
            {
                query.Criteria.AddCondition("mode", ConditionOperator.Equal, filter.ModeFilter.Value);
            }

            if (filter.CorrelationIdFilter.HasValue && filter.CorrelationIdFilter.Value != Guid.Empty)
            {
                query.Criteria.AddCondition("correlationid", ConditionOperator.Equal, filter.CorrelationIdFilter.Value);
            }

            if (filter.StatusFilter == "Exceptions Only")
            {
                query.Criteria.AddCondition("exceptiondetails", ConditionOperator.NotNull);
            }
            else if (filter.StatusFilter == "Success Only")
            {
                query.Criteria.AddCondition("exceptiondetails", ConditionOperator.Null);
            }

            var results = service.RetrieveMultiple(query);
            var logs = new List<PluginTraceLogItem>();

            foreach (var ent in results.Entities)
            {
                var stepId = ent.Contains("pluginstepid") ? ent.GetAttributeValue<Guid>("pluginstepid") : Guid.Empty;
                var typeName = ent.GetAttributeValue<string>("typename") ?? string.Empty;

                int stageCode = 0;
                if (stepId != Guid.Empty && stepStageMap != null && stepStageMap.TryGetValue(stepId, out int stg))
                {
                    stageCode = stg;
                }
                else
                {
                    var typeLower = typeName.ToLowerInvariant();
                    if (typeLower.Contains("preval")) stageCode = 10;
                    else if (typeLower.Contains("preop") || typeLower.Contains(".pre") || typeLower.Contains("pre_")) stageCode = 20;
                    else if (typeLower.Contains("postop") || typeLower.Contains(".post") || typeLower.Contains("post_")) stageCode = 40;
                }

                var item = new PluginTraceLogItem
                {
                    Id = ent.Id,
                    PluginStepId = stepId,
                    TypeName = typeName,
                    MessageName = ent.GetAttributeValue<string>("messagename") ?? string.Empty,
                    PrimaryEntity = ent.GetAttributeValue<string>("primaryentity") ?? string.Empty,
                    StageCode = stageCode,
                    ModeCode = ent.Contains("mode") && ent["mode"] is OptionSetValue mOpt ? mOpt.Value : 0,
                    Depth = ent.GetAttributeValue<int>("depth"),
                    DurationMs = ent.GetAttributeValue<int>("performanceexecutionduration"),
                    StartTime = ent.GetAttributeValue<DateTime?>("performanceexecutionstarttime")?.ToLocalTime(),
                    CorrelationId = ent.GetAttributeValue<Guid>("correlationid"),
                    MessageBlock = ent.GetAttributeValue<string>("messageblock") ?? string.Empty,
                    ExceptionDetails = ent.GetAttributeValue<string>("exceptiondetails") ?? string.Empty,
                    OperationTypeCode = ent.Contains("operationtype") && ent["operationtype"] is OptionSetValue oOpt ? oOpt.Value : 1
                };

                logs.Add(item);
            }

            // Client-side filtering for Stage / Duration / Search text
            IEnumerable<PluginTraceLogItem> filtered = logs;

            if (filter.StageFilter.HasValue && filter.StageFilter.Value > 0)
            {
                filtered = filtered.Where(l => l.StageCode == filter.StageFilter.Value);
            }

            if (filter.StatusFilter == "Slow Only (>2s)")
            {
                filtered = filtered.Where(l => l.DurationMs >= 2000);
            }

            if (!string.IsNullOrWhiteSpace(filter.TextSearch))
            {
                if (filter.UseRegex)
                {
                    try
                    {
                        var regex = new Regex(filter.TextSearch, RegexOptions.IgnoreCase);
                        filtered = filtered.Where(l => 
                            regex.IsMatch(l.MessageBlock) || 
                            regex.IsMatch(l.ExceptionDetails) || 
                            regex.IsMatch(l.TypeName));
                    }
                    catch
                    {
                        // Fallback to substring if regex is invalid
                        filtered = filtered.Where(l => 
                            l.MessageBlock.IndexOf(filter.TextSearch, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            l.ExceptionDetails.IndexOf(filter.TextSearch, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            l.TypeName.IndexOf(filter.TextSearch, StringComparison.OrdinalIgnoreCase) >= 0);
                    }
                }
                else
                {
                    filtered = filtered.Where(l => 
                        l.MessageBlock.IndexOf(filter.TextSearch, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        l.ExceptionDetails.IndexOf(filter.TextSearch, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        l.TypeName.IndexOf(filter.TextSearch, StringComparison.OrdinalIgnoreCase) >= 0);
                }
            }

            return filtered.ToList();
        }

        public static List<CorrelationTransactionGroup> GroupByCorrelation(List<PluginTraceLogItem> logs)
        {
            var groups = new List<CorrelationTransactionGroup>();

            var grouped = logs.GroupBy(l => l.CorrelationId);
            foreach (var g in grouped)
            {
                var sortedSteps = g.OrderBy(s => s.StartTime).ThenBy(s => s.Depth).ThenBy(s => s.StageCode).ToList();
                var first = sortedSteps.FirstOrDefault();
                var last = sortedSteps.LastOrDefault();

                int totalDuration = 0;
                if (first?.StartTime != null && last?.StartTime != null)
                {
                    var endEst = last.StartTime.Value.AddMilliseconds(last.DurationMs);
                    var span = (endEst - first.StartTime.Value).TotalMilliseconds;
                    totalDuration = (int)Math.Max(span, sortedSteps.Sum(s => s.DurationMs));
                }
                else
                {
                    totalDuration = sortedSteps.Sum(s => s.DurationMs);
                }

                groups.Add(new CorrelationTransactionGroup
                {
                    CorrelationId = g.Key,
                    StartTime = first?.StartTime,
                    EndTime = last?.StartTime?.AddMilliseconds(last.DurationMs),
                    TotalDurationMs = totalDuration,
                    Steps = sortedSteps
                });
            }

            return groups.OrderByDescending(g => g.StartTime ?? DateTime.MinValue).ToList();
        }

        public static TraceStatistics CalculateStatistics(List<PluginTraceLogItem> logs)
        {
            var stats = new TraceStatistics
            {
                TotalLogs = logs.Count,
                ExceptionCount = logs.Count(l => l.HasException),
                SlowCount = logs.Count(l => l.IsSlow)
            };

            if (logs.Count > 0)
            {
                stats.AvgDurationMs = logs.Average(l => l.DurationMs);
                var sortedDurations = logs.Select(l => l.DurationMs).OrderBy(d => d).ToList();

                stats.P50DurationMs = GetPercentile(sortedDurations, 0.50);
                stats.P95DurationMs = GetPercentile(sortedDurations, 0.95);
                stats.P99DurationMs = GetPercentile(sortedDurations, 0.99);

                // Estimate storage: each char in Unicode is 2 bytes + 250 bytes fixed row metadata
                long totalBytes = 0;
                foreach (var log in logs)
                {
                    long rowBytes = 250;
                    rowBytes += (log.TypeName.Length + log.MessageName.Length + log.PrimaryEntity.Length) * 2;
                    rowBytes += (log.MessageBlock.Length + log.ExceptionDetails.Length) * 2;
                    totalBytes += rowBytes;
                }
                stats.EstimatedStorageBytes = totalBytes;
            }

            return stats;
        }

        private static int GetPercentile(List<int> sorted, double percentile)
        {
            if (sorted == null || sorted.Count == 0) return 0;
            int index = (int)Math.Ceiling(percentile * sorted.Count) - 1;
            index = Math.Max(0, Math.Min(index, sorted.Count - 1));
            return sorted[index];
        }

        public static DecodedExceptionInfo DecodeException(string rawException)
        {
            var result = new DecodedExceptionInfo { RawDetails = rawException ?? string.Empty };
            if (string.IsNullOrWhiteSpace(rawException))
            {
                return result;
            }

            var lines = rawException.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            // 1. Root exception type & message
            // E.g.: "System.ServiceModel.FaultException`1[Microsoft.Xrm.Sdk.OrganizationServiceFault]: Custom Error..."
            // Or: "System.InvalidPluginExecutionException: Total count exceeds maximum allowed."
            var firstLine = lines.FirstOrDefault() ?? "";
            var matchFirst = Regex.Match(firstLine, @"^(?<type>[\w\.]+(Exception|Fault)(`\d\[[^\]]+\])?):\s*(?<msg>.*)$");
            if (matchFirst.Success)
            {
                result.ExceptionType = matchFirst.Groups["type"].Value;
                result.Message = matchFirst.Groups["msg"].Value;
            }
            else
            {
                result.ExceptionType = "Exception";
                result.Message = firstLine;
            }

            // 2. Parse Stack Frames
            // E.g.: "   at Contoso.Plugins.AccountPreOperation.Execute(IServiceProvider serviceProvider) in C:\Dev\AccountPreOperation.cs:line 64"
            var frameRegex = new Regex(@"^\s*at\s+(?<method>[^\(\r\n]+(?:\([^\)]*\))?)(?:\s+in\s+(?<file>.*):line\s+(?<line>\d+))?");

            foreach (var line in lines)
            {
                var m = frameRegex.Match(line);
                if (m.Success)
                {
                    var fullMethod = m.Groups["method"].Value.Trim();
                    var file = m.Groups["file"].Value.Trim();
                    var lineNum = m.Groups["line"].Value.Trim();

                    result.StackFrames.Add(line.Trim());

                    // Capture the first application stack frame (non-System, non-Microsoft if possible)
                    if (string.IsNullOrEmpty(result.FailingMethod))
                    {
                        result.FailingMethod = fullMethod;
                        result.SourceFile = file;
                        result.LineNumber = lineNum;

                        if (fullMethod.Contains("."))
                        {
                            var parts = fullMethod.Split('(')[0].Split('.');
                            if (parts.Length >= 2)
                            {
                                result.FailingClass = string.Join(".", parts.Take(parts.Length - 1));
                                result.FailingMethod = parts.Last();
                            }
                        }
                    }
                }
                else if (line.Trim().StartsWith("Inner Exception:", StringComparison.OrdinalIgnoreCase) || 
                         line.Trim().StartsWith("--- End of inner exception stack trace ---", StringComparison.OrdinalIgnoreCase))
                {
                    result.InnerExceptions.Add(line.Trim());
                }
            }

            return result;
        }

        public static int PurgeTraceLogs(IOrganizationService service, DateTime olderThanDate, bool onlySuccessful, Action<string, int>? progressCallback)
        {
            var query = new QueryExpression("plugintracelog")
            {
                ColumnSet = new ColumnSet("plugintracelogid"),
                TopCount = 2000
            };

            query.Criteria.AddCondition("performanceexecutionstarttime", ConditionOperator.LessEqual, olderThanDate);

            if (onlySuccessful)
            {
                query.Criteria.AddCondition("exceptiondetails", ConditionOperator.Null);
            }

            progressCallback?.Invoke("Querying logs eligible for purge...", 10);
            var results = service.RetrieveMultiple(query);
            int totalEligible = results.Entities.Count;

            if (totalEligible == 0)
            {
                progressCallback?.Invoke("No trace logs match the purge criteria.", 100);
                return 0;
            }

            progressCallback?.Invoke($"Purging {totalEligible} trace logs...", 20);

            // Batch delete in chunks of 200
            int deleted = 0;
            int batchSize = 200;
            var entities = results.Entities.ToList();

            for (int i = 0; i < entities.Count; i += batchSize)
            {
                var batch = entities.Skip(i).Take(batchSize).ToList();
                var req = new ExecuteMultipleRequest
                {
                    Requests = new OrganizationRequestCollection(),
                    Settings = new ExecuteMultipleSettings
                    {
                        ContinueOnError = true,
                        ReturnResponses = false
                    }
                };

                foreach (var item in batch)
                {
                    req.Requests.Add(new DeleteRequest { Target = item.ToEntityReference() });
                }

                service.Execute(req);
                deleted += batch.Count;

                int pct = 20 + (int)((deleted / (double)totalEligible) * 80);
                progressCallback?.Invoke($"Purged {deleted} of {totalEligible} logs...", Math.Min(pct, 99));
            }

            progressCallback?.Invoke($"Successfully purged {deleted} trace logs.", 100);
            return deleted;
        }
    }
}
