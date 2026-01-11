using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Collections.Generic;

// Simple Axe JSON processor for this workspace.
// Usage: run the compiled executable, it will scan PlaywrightTests/accessibility for *_axe_report_*.json
// and produce markdown/csv summaries and a suggested CSS patch for color-contrast failures.

class Program
{
    static int Main(string[] args)
    {
        // Determine repository root: walk up from current directory until we find a folder that contains 'PlaywrightTests' directory
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        DirectoryInfo? repoRootDir = null;
        while (dir != null)
        {
            var candidate = Path.Combine(dir.FullName, "PlaywrightTests");
            if (Directory.Exists(candidate)) { repoRootDir = dir; break; }
            dir = dir.Parent;
        }
        if (repoRootDir == null)
        {
            Console.WriteLine("Could not locate repository root (folder containing PlaywrightTests). Ensure you run this tool inside the repository.");
            return 1;
        }
        var repoRoot = repoRootDir.FullName;
        var reportsDir = Path.Combine(repoRoot, "PlaywrightTests", "accessibility");
        if (!Directory.Exists(reportsDir))
        {
            Console.WriteLine($"Reports directory not found: {reportsDir}");
            return 1;
        }

        var jsonFiles = Directory.EnumerateFiles(reportsDir, "*_axe_report_*.json", SearchOption.TopDirectoryOnly).ToList();
        if (!jsonFiles.Any())
        {
            Console.WriteLine("No axe report JSON files found in: " + reportsDir);
            return 0;
        }

        var md = new StringBuilder();
        var csv = new StringBuilder();
        csv.AppendLine("report,rule,impact,nodeIndex,selector,html_snippet");
        md.AppendLine("# Axe Accessibility Summary\n");

        var contrastSelectors = new HashSet<string>();

        foreach (var file in jsonFiles)
        {
            Console.WriteLine("Processing " + file);
            var text = File.ReadAllText(file);
            try
            {
                using var doc = JsonDocument.Parse(text);
                var root = doc.RootElement;
                if (!root.TryGetProperty("violations", out var violations)) continue;

                md.AppendLine($"## {Path.GetFileName(file)}\n");

                int vIdx = 0;
                foreach (var viol in violations.EnumerateArray())
                {
                    vIdx++;
                    var id = viol.TryGetProperty("id", out var idEl) ? idEl.GetString() ?? "" : "";
                    var impact = viol.TryGetProperty("impact", out var imp) ? imp.GetString() ?? "" : "";
                    var help = viol.TryGetProperty("help", out var helpEl) ? helpEl.GetString() ?? "" : "";
                    md.AppendLine($"### {vIdx}) {id} ({impact})\n");
                    md.AppendLine($"**Help:** {help}\n");

                    if (viol.TryGetProperty("nodes", out var nodes) && nodes.ValueKind == JsonValueKind.Array)
                    {
                        int nIdx = 0;
                        foreach (var node in nodes.EnumerateArray())
                        {
                            nIdx++;
                            var selectors = new List<string>();
                            if (node.TryGetProperty("target", out var targetArr) && targetArr.ValueKind == JsonValueKind.Array)
                            {
                                foreach (var t in targetArr.EnumerateArray())
                                {
                                    try { selectors.Add(t.GetString() ?? ""); } catch { }
                                }
                            }
                            var selector = selectors.Any() ? string.Join(" | ", selectors) : "(no selector)";
                            var html = node.TryGetProperty("html", out var htmlEl) ? (htmlEl.GetString() ?? "") : "";
                            var snippet = Truncate(html.Replace("\n", " ").Replace("\r", " ").Trim(), 200);

                            md.AppendLine($"- Node {nIdx}: selectors: `{selector}`\n");
                            md.AppendLine($"  - HTML snippet: `{EscapeMarkdown(snippet)}`\n");

                            csv.AppendLine($"{Path.GetFileName(file)},{EscapeCsv(id)},{EscapeCsv(impact)},{nIdx},{EscapeCsv(selector)},{EscapeCsv(snippet)}");

                            // If color-contrast rule, collect selector for CSS suggestion
                            if (id == "color-contrast")
                            {
                                // Add each selector separately
                                foreach (var s in selectors)
                                {
                                    if (!string.IsNullOrWhiteSpace(s)) contrastSelectors.Add(s);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to parse " + file + ": " + ex.Message);
            }
        }

        // Write outputs
        var mdPath = Path.Combine(reportsDir, "axe_report_summary.md");
        File.WriteAllText(mdPath, md.ToString());
        var csvPath = Path.Combine(reportsDir, "axe_report_summary.csv");
        File.WriteAllText(csvPath, csv.ToString());
        Console.WriteLine("Wrote: " + mdPath);
        Console.WriteLine("Wrote: " + csvPath);

        // Produce suggested CSS for contrast selectors
        if (contrastSelectors.Any())
        {
            var cssSb = new StringBuilder();
            cssSb.AppendLine("/* Suggested contrast overrides generated by tools/AxeProcessor */");
            cssSb.AppendLine("/* These rules set a high-contrast background/text for cookie controls found by axe. Review before applying. */\n");
            foreach (var s in contrastSelectors.Take(200))
            {
                var safe = s.Replace("\"", "\\\"");
                cssSb.AppendLine($"{s} {{\n  color: #0b2d6b !important;\n  background-color: #ffffff !important;\n}}\n");
            }
            var suggestedCssPath = Path.Combine(reportsDir, "cc-contrast-suggested.css");
            File.WriteAllText(suggestedCssPath, cssSb.ToString());
            Console.WriteLine("Wrote suggested CSS: " + suggestedCssPath);

            // Create a git-style patch comparing existing cc-contrast-fix.css (if present)
            var existingPath = Path.Combine(repoRoot, "PlaywrightTests", "accessibility", "cc-contrast-fix.css");
            if (File.Exists(existingPath))
            {
                var old = File.ReadAllText(existingPath).Split(new[] {"\r\n","\n"}, StringSplitOptions.None);
                var neu = File.ReadAllText(suggestedCssPath).Split(new[] {"\r\n","\n"}, StringSplitOptions.None);
                var patchPath = Path.Combine(reportsDir, "cc-contrast-suggested.patch");
                File.WriteAllText(patchPath, UnifiedDiff("accessibility/cc-contrast-fix.css", "accessibility/cc-contrast-suggested.css", old, neu));
                Console.WriteLine("Wrote patch: " + patchPath);
            }
        }
        else
        {
            Console.WriteLine("No color-contrast selectors detected in reports.");
        }

        // Search for static occurrences of aria-label="Pagination" in repo
        var repoFiles = Directory.EnumerateFiles(repoRoot, "*.*", SearchOption.AllDirectories)
            .Where(p => p.EndsWith(".html", StringComparison.OrdinalIgnoreCase) || p.EndsWith(".cshtml", StringComparison.OrdinalIgnoreCase) || p.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) || p.EndsWith(".ts", StringComparison.OrdinalIgnoreCase) || p.EndsWith(".js", StringComparison.OrdinalIgnoreCase))
            .ToList();
        var paginationMatches = new List<string>();
        foreach (var f in repoFiles)
        {
            try
            {
                var content = File.ReadAllText(f);
                if (content.Contains("aria-label=\"Pagination\"")) paginationMatches.Add(f);
            }
            catch { }
        }
        var reportFilePath = Path.Combine(reportsDir, "pagination_fix_report.txt");
        var reportSb = new StringBuilder();
        reportSb.AppendLine("Files containing aria-label=\"Pagination\":");
        foreach (var m in paginationMatches)
        {
            reportSb.AppendLine(m);
        }
        File.WriteAllText(reportFilePath, reportSb.ToString());
        Console.WriteLine("Wrote pagination report: " + reportFilePath);

        return 0;
    }

    static string Truncate(string value, int max)
    {
        if (string.IsNullOrEmpty(value)) return "";
        return value.Length <= max ? value : value.Substring(0, max) + "...";
    }

    static string EscapeCsv(string s)
    {
        if (s == null) return "";
        if (s.Contains(',') || s.Contains('"') || s.Contains('\n'))
        {
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }
        return s;
    }

    static string EscapeMarkdown(string s)
    {
        if (s == null) return "";
        return s.Replace("`", "\\`");
    }

    static string UnifiedDiff(string oldPath, string newPath, string[] oldLines, string[] newLines)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"*** {oldPath}");
        sb.AppendLine($"--- {newPath}");
        sb.AppendLine("*** changes");
        int max = Math.Max(oldLines.Length, newLines.Length);
        for (int i = 0; i < max; i++)
        {
            var o = i < oldLines.Length ? oldLines[i] : null;
            var n = i < newLines.Length ? newLines[i] : null;
            if (o == n) continue;
            if (o != null) sb.AppendLine("- " + o);
            if (n != null) sb.AppendLine("+ " + n);
        }
        return sb.ToString();
    }
}
