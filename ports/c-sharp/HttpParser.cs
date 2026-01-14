using System.Text.RegularExpressions;

namespace HttpRunner
{
    /// <summary>
    /// Parser for .http files (REST Client format).
    /// Supports parsing HTTP requests with headers, body, variables, and comments.
    /// </summary>
    public class HttpParser
    {
        private readonly Dictionary<string, string> _variables;

        public HttpParser(Dictionary<string, string>? variables = null)
        {
            _variables = variables ?? new Dictionary<string, string>();
        }

        /// <summary>
        /// Parse a .http file and return a list of HTTP requests.
        /// </summary>
        public List<HttpRequest> ParseFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"File not found: {filePath}");
            }

            string content = File.ReadAllText(filePath, System.Text.Encoding.UTF8);
            return ParseContent(content);
        }

        /// <summary>
        /// Parse HTTP request content.
        /// </summary>
        public List<HttpRequest> ParseContent(string content)
        {
            var requests = new List<HttpRequest>();

            // Split by request separators (### or ### with name)
            var requestBlocks = Regex.Split(content, @"^###\s*(.*?)$", RegexOptions.Multiline);

            // First element is content before first ###, rest are alternating name/content
            if (requestBlocks.Length == 1)
            {
                // No separators, treat entire content as one request
                var request = ParseSingleRequest(requestBlocks[0], null);
                if (request != null)
                {
                    requests.Add(request);
                }
            }
            else
            {
                // Process blocks: skip first (pre-first-###), then pairs of name/content
                for (int i = 1; i < requestBlocks.Length; i += 2)
                {
                    string? name = i < requestBlocks.Length ? requestBlocks[i].Trim() : null;
                    if (string.IsNullOrWhiteSpace(name)) name = null;
                    
                    string requestContent = (i + 1 < requestBlocks.Length) ? requestBlocks[i + 1] : "";

                    var request = ParseSingleRequest(requestContent, name);
                    if (request != null)
                    {
                        requests.Add(request);
                    }
                }
            }

            return requests;
        }

        private HttpRequest? ParseSingleRequest(string content, string? name)
        {
            var lines = content.Trim().Split('\n');
            if (lines.Length == 0)
            {
                return null;
            }

            // Find the request line (method + URL)
            string? requestLine = null;
            int requestLineIdx = -1;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith('#'))
                {
                    continue;
                }

                // Check if it's a request line (starts with HTTP method)
                var methodMatch = Regex.Match(line, @"^(GET|POST|PUT|DELETE|PATCH|HEAD|OPTIONS)\s+(.+)$", RegexOptions.IgnoreCase);
                if (methodMatch.Success)
                {
                    requestLine = line;
                    requestLineIdx = i;
                    break;
                }
            }

            if (requestLine == null)
            {
                return null;
            }

            // Parse method and URL
            var methodMatch2 = Regex.Match(requestLine, @"^(GET|POST|PUT|DELETE|PATCH|HEAD|OPTIONS)\s+(.+)$", RegexOptions.IgnoreCase);
            string method = methodMatch2.Groups[1].Value.ToUpper();
            string url = methodMatch2.Groups[2].Value.Trim();

            // Substitute variables in URL
            url = SubstituteVariables(url);

            // Parse headers (lines between request line and blank line/body)
            var headers = new Dictionary<string, string>();
            int headerEndIdx = lines.Length;

            for (int i = requestLineIdx + 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();

                if (string.IsNullOrEmpty(line))
                {
                    headerEndIdx = i;
                    break;
                }

                if (line.StartsWith('#'))
                {
                    continue;
                }

                // Check if it's a header (key: value)
                if (line.Contains(':'))
                {
                    var parts = line.Split(':', 2);
                    string key = parts[0].Trim();
                    string value = parts.Length > 1 ? parts[1].Trim() : "";
                    headers[key] = SubstituteVariables(value);
                }
                else
                {
                    // Not a header, might be start of body
                    headerEndIdx = i;
                    break;
                }
            }

            // Parse body (everything after headers)
            string? body = null;
            var bodyLines = new List<string>();

            for (int i = headerEndIdx + 1; i < lines.Length; i++)
            {
                string line = lines[i];
                // Skip comments
                if (!line.Trim().StartsWith('#'))
                {
                    bodyLines.Add(line);
                }
            }

            if (bodyLines.Count > 0)
            {
                body = string.Join('\n', bodyLines).Trim();
                body = SubstituteVariables(body);
            }

            var request = new HttpRequest(method, url, headers)
            {
                Body = body,
                Name = name
            };

            // Copy variables
            foreach (var kvp in _variables)
            {
                request.Variables[kvp.Key] = kvp.Value;
            }

            return request;
        }

        private string SubstituteVariables(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            // Replace {{variable}} or {{$variable}}
            return Regex.Replace(text, @"\{\{\s*\$?(\w+)\s*\}\}", match =>
            {
                string varName = match.Groups[1].Value.Trim();
                // Remove $ prefix if present
                if (varName.StartsWith('$'))
                {
                    varName = varName.Substring(1);
                }
                return _variables.TryGetValue(varName, out string? value) ? value : match.Value;
            });
        }
    }
}

