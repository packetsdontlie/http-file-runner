using System.Diagnostics;

namespace HttpRunner
{
    /// <summary>
    /// Executes HTTP requests and returns detailed results.
    /// </summary>
    public class RequestExecutor : IDisposable
    {
        private readonly int _timeout;
        private readonly bool _verifySsl;
        private readonly HttpClient _httpClient;
        private readonly HttpClientHandler? _handler;

        public RequestExecutor(int timeout = 30, bool verifySsl = true)
        {
            _timeout = timeout;
            _verifySsl = verifySsl;
            
            // Configure SSL verification
            if (!verifySsl)
            {
                // Note: In production, you should use proper certificate validation
                // This is a simplified approach for development
                _handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = 
                        (sender, certificate, chain, sslPolicyErrors) => true
                };
                _httpClient = new HttpClient(_handler)
                {
                    Timeout = TimeSpan.FromSeconds(timeout)
                };
            }
            else
            {
                _httpClient = new HttpClient
                {
                    Timeout = TimeSpan.FromSeconds(timeout)
                };
            }
        }

        /// <summary>
        /// Execute an HTTP request.
        /// </summary>
        public async Task<RequestResult> ExecuteAsync(HttpRequest httpRequest)
        {
            var result = new RequestResult(httpRequest);

            try
            {
                // Prepare request
                var method = new HttpMethod(httpRequest.Method);
                var request = new HttpRequestMessage(method, httpRequest.Url);

                // Add headers
                foreach (var header in httpRequest.Headers)
                {
                    try
                    {
                        // Some headers need to be set on the HttpClient or as content headers
                        if (header.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
                        {
                            // Will be set with content
                            continue;
                        }
                        request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                    }
                    catch
                    {
                        // Skip headers that can't be added
                    }
                }

                // Add body if present
                if (!string.IsNullOrEmpty(httpRequest.Body))
                {
                    request.Content = new StringContent(httpRequest.Body, System.Text.Encoding.UTF8);
                    
                    // Set Content-Type header if specified
                    if (httpRequest.Headers.TryGetValue("Content-Type", out string? contentType))
                    {
                        request.Content.Headers.ContentType = 
                            System.Net.Http.Headers.MediaTypeHeaderValue.Parse(contentType);
                    }
                }

                // Start timing
                var stopwatch = Stopwatch.StartNew();

                // Execute request
                var response = await _httpClient.SendAsync(request);

                // Calculate response time
                stopwatch.Stop();
                result.ResponseTime = stopwatch.Elapsed.TotalSeconds;

                // Extract response details
                result.StatusCode = (int)response.StatusCode;
                
                foreach (var header in response.Headers)
                {
                    result.ResponseHeaders[header.Key] = string.Join(", ", header.Value);
                }

                foreach (var header in response.Content.Headers)
                {
                    result.ResponseHeaders[header.Key] = string.Join(", ", header.Value);
                }

                result.ContentType = response.Content.Headers.ContentType?.ToString() 
                    ?? result.ResponseHeaders.GetValueOrDefault("Content-Type");

                // Try to decode response body
                try
                {
                    result.ResponseBody = await response.Content.ReadAsStringAsync();
                }
                catch
                {
                    var bytes = await response.Content.ReadAsByteArrayAsync();
                    result.ResponseBody = Convert.ToBase64String(bytes);
                }

                // Determine success (2xx status codes)
                result.Success = response.StatusCode >= System.Net.HttpStatusCode.OK &&
                                 response.StatusCode < System.Net.HttpStatusCode.MultipleChoices;

            }
            catch (TaskCanceledException) when (result.ResponseTime >= _timeout)
            {
                result.Error = $"Request timed out after {_timeout} seconds";
            }
            catch (HttpRequestException ex)
            {
                result.Error = $"Request error: {ex.Message}";
            }
            catch (Exception ex)
            {
                result.Error = $"Unexpected error: {ex.Message}";
            }

            return result;
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
            _handler?.Dispose();
        }
    }
}

