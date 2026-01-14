namespace HttpRunner
{
    /// <summary>
    /// Result of executing an HTTP request.
    /// </summary>
    public class RequestResult
    {
        public HttpRequest Request { get; set; }
        public int? StatusCode { get; set; }
        public Dictionary<string, string> ResponseHeaders { get; set; }
        public string? ResponseBody { get; set; }
        public double ResponseTime { get; set; }
        public bool Success { get; set; }
        public string? Error { get; set; }
        public string? ContentType { get; set; }

        public RequestResult(HttpRequest request)
        {
            Request = request;
            ResponseHeaders = new Dictionary<string, string>();
        }
    }
}

