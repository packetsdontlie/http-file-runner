namespace HttpRunner
{
    /// <summary>
    /// Represents a parsed HTTP request.
    /// </summary>
    public class HttpRequest
    {
        public string Method { get; set; }
        public string Url { get; set; }
        public Dictionary<string, string> Headers { get; set; }
        public string? Body { get; set; }
        public string? Name { get; set; }
        public Dictionary<string, string> Variables { get; set; }

        public HttpRequest()
        {
            Method = string.Empty;
            Url = string.Empty;
            Headers = new Dictionary<string, string>();
            Variables = new Dictionary<string, string>();
        }

        public HttpRequest(string method, string url, Dictionary<string, string> headers)
        {
            Method = method;
            Url = url;
            Headers = headers ?? new Dictionary<string, string>();
            Variables = new Dictionary<string, string>();
        }
    }
}

