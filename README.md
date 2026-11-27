# Plugin Trace Log Viewer and Profiler

Interactive profiling and diagnostic console for Microsoft Dataverse plugin trace logs.

## Core Capabilities
- **Waterfall Execution Timeline**: Pipeline stages (Pre-Validation, Pre-Operation, Post-Operation) grouped by correlation ID.
- **Infinite Loop & Depth Recursion Detector**: Highlights recursive executions where Depth >= 3 or the same step runs multiple times in one transaction.
- **Instant Root-Cause Fix Advisor**: Pattern-matched diagnosis for missing security privileges, 120s sandbox timeouts, optimistic concurrency conflicts, null references, and recursion errors with step-by-step resolution.
- **Profiler Package Replay Exporter**: 1-click export of replay profile XML files ready to import directly into the Plugin Registration Tool or Visual Studio debugger.
- **Execution Comparator (Diff)**: Side-by-side comparison of two executions (Fast Run vs Slow Run) with duration delta and trace message diff.
- **Live Stream Mode**: Configurable background polling (2s to 10s) to monitor traces in real time during testing.
- **Live Org Tracing Switcher**: Toggle Dataverse plugin tracing (All, Exceptions, Off) directly from the tool header.
- **Message Search & Filter Autocomplete**: Text and regex search with searchable selectors for assemblies, plugin types, and entities.
- **Storage Cleanup**: Batch purges historical successful logs to reclaim database capacity.

## Author & Sponsor
Created by Apoorv Gupta.
Sponsor ongoing development: https://github.com/sponsors/apoorvgupta1709
License: MIT