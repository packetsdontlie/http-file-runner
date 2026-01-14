using System.Text.Json;

namespace HttpRunner
{
    /// <summary>
    /// Formats and displays HTTP test results.
    /// </summary>
    public class OutputFormatter
    {
        // ANSI color codes
        private const string Green = "\u001b[92m";
        private const string Red = "\u001b[91m";
        private const string Yellow = "\u001b[93m";
        private const string Blue = "\u001b[94m";
        private const string Cyan = "\u001b[96m";
        private const string Magenta = "\u001b[95m";
        private const string Reset = "\u001b[0m";
        private const string Bold = "\u001b[1m";

        private readonly bool _color;
        private readonly bool _verbose;

        public OutputFormatter(bool color = true, bool verbose = false)
        {
            _color = color;
            _verbose = verbose;
        }

        private string Colorize(string text, string color)
        {
            return _color ? $"{color}{text}{Reset}" : text;
        }

        /// <summary>
        /// Format a list of request results.
        /// </summary>
        public string FormatResults(List<RequestResult> results)
        {
            var output = new List<string>();

            // Summary header
            output.Add(FormatSummary(results));
            output.Add("");

            // Individual request results
            for (int i = 0; i < results.Count; i++)
            {
                output.Add(FormatSingleResult(results[i], i + 1, results.Count));
                output.Add("");
            }

            // Overall statistics
            output.Add(FormatStatistics(results));

            return string.Join("\n", output);
        }

        private string FormatSummary(List<RequestResult> results)
        {
            int total = results.Count;
            int successful = results.Count(r => r.Success);
            int failed = total - successful;

            string statusColor = failed == 0 ? Green : Red;
            string statusText = failed == 0 ? "PASSED" : "FAILED";

            var summary = $"{Bold}Test Summary{Reset}\n";
            summary += $"  Total Requests: {total}\n";
            summary += $"  {Colorize("✓ Successful", Green)}: {successful}\n";
            summary += $"  {Colorize("✗ Failed", Red)}: {failed}\n";
            summary += $"  Status: {Colorize(statusText, statusColor)}";

            return summary;
        }

        private string FormatSingleResult(RequestResult result, int index, int total)
        {
            var lines = new List<string>();

            // Request header
            string requestName = result.Request.Name ?? $"Request {index}";
            string statusIcon = result.Success ? "✓" : "✗";
            string statusColor = result.Success ? Green : Red;

            string header = $"{Bold}[{index}/{total}] {requestName}{Reset}";
            if (!string.IsNullOrEmpty(result.Error))
            {
                header += $" {Colorize(statusIcon + " ERROR", Red)}";
            }
            else if (result.StatusCode.HasValue)
            {
                header += $" {Colorize(statusIcon + " " + result.StatusCode.Value, statusColor)}";
            }

            lines.Add(header);

            // Request details
            lines.Add($"  {Colorize("Method:", Cyan)} {result.Request.Method}");
            lines.Add($"  {Colorize("URL:", Cyan)} {result.Request.Url}");

            if (result.ResponseTime > 0)
            {
                string timeColor = result.ResponseTime < 1.0 ? Green : 
                                  result.ResponseTime < 3.0 ? Yellow : Red;
                lines.Add($"  {Colorize("Time:", Cyan)} {Colorize($"{result.ResponseTime:F3}s", timeColor)}");
            }

            // Error details
            if (!string.IsNullOrEmpty(result.Error))
            {
                lines.Add($"  {Colorize("Error:", Red)} {result.Error}");
            }

            // Response details
            if (result.StatusCode.HasValue)
            {
                string statusColor2 = GetStatusColor(result.StatusCode.Value);
                lines.Add($"  {Colorize("Status:", Cyan)} {Colorize(result.StatusCode.Value.ToString(), statusColor2)}");
            }

            if (!string.IsNullOrEmpty(result.ContentType))
            {
                lines.Add($"  {Colorize("Content-Type:", Cyan)} {result.ContentType}");
            }

            // Response body preview
            if (!string.IsNullOrEmpty(result.ResponseBody) && _verbose)
            {
                string bodyPreview = FormatResponseBody(result.ResponseBody, result.ContentType);
                if (!string.IsNullOrEmpty(bodyPreview))
                {
                    lines.Add($"  {Colorize("Response:", Cyan)}");
                    foreach (string line in bodyPreview.Split('\n'))
                    {
                        lines.Add($"    {line}");
                    }
                }
            }

            return string.Join("\n", lines);
        }

        private string FormatResponseBody(string body, string? contentType)
        {
            if (string.IsNullOrEmpty(body))
            {
                return "";
            }

            // Limit body length
            const int maxLength = 500;
            if (body.Length > maxLength)
            {
                body = body.Substring(0, maxLength) + "... (truncated)";
            }

            // Try to pretty-print JSON
            if (!string.IsNullOrEmpty(contentType) && contentType.ToLower().Contains("json"))
            {
                try
                {
                    using var doc = JsonDocument.Parse(body);
                    var options = new JsonSerializerOptions { WriteIndented = true };
                    return JsonSerializer.Serialize(doc, options);
                }
                catch
                {
                    // Not valid JSON, return as-is
                }
            }

            return body;
        }

        private string GetStatusColor(int statusCode)
        {
            if (statusCode >= 200 && statusCode < 300)
            {
                return Green;
            }
            else if (statusCode >= 300 && statusCode < 400)
            {
                return Yellow;
            }
            else if (statusCode >= 400 && statusCode < 500)
            {
                return Red;
            }
            else if (statusCode >= 500 && statusCode < 600)
            {
                return Red;
            }
            else
            {
                return Reset;
            }
        }

        private string FormatStatistics(List<RequestResult> results)
        {
            if (results.Count == 0)
            {
                return "";
            }

            var successfulResults = results.Where(r => r.Success && r.ResponseTime > 0).ToList();

            var lines = new List<string> { $"{Bold}Statistics{Reset}" };

            if (successfulResults.Count > 0)
            {
                var responseTimes = successfulResults.Select(r => r.ResponseTime).ToList();
                double avgTime = responseTimes.Average();
                double minTime = responseTimes.Min();
                double maxTime = responseTimes.Max();

                lines.Add($"  Average Response Time: {avgTime:F3}s");
                lines.Add($"  Min Response Time: {minTime:F3}s");
                lines.Add($"  Max Response Time: {maxTime:F3}s");
            }

            double totalTime = results.Where(r => r.ResponseTime > 0).Sum(r => r.ResponseTime);
            lines.Add($"  Total Execution Time: {totalTime:F3}s");

            return string.Join("\n", lines);
        }
    }
}

