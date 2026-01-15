namespace HttpRunner
{
    /// <summary>
    /// HTTP Runner - Execute .http files and test APIs.
    /// Main CLI entry point.
    /// </summary>
    class Program
    {
        static async Task<int> Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Usage: HttpRunner <http-file> [options]");
                Console.WriteLine();
                Console.WriteLine("Options:");
                Console.WriteLine("  -v, --verbose              Show verbose output including response bodies");
                Console.WriteLine("  --variables <file>         Path to variables file (KEY=VALUE format)");
                Console.WriteLine("  --timeout <seconds>       Request timeout in seconds (default: 30)");
                Console.WriteLine("  --no-verify-ssl          Disable SSL certificate verification");
                Console.WriteLine("  --no-color                Disable colored output");
                Console.WriteLine("  --exit-on-failure         Exit with non-zero code if any request fails");
                return 1;
            }

            string? httpFile = null;
            bool verbose = false;
            string? variablesFile = null;
            int timeout = 30;
            bool noVerifySsl = false;
            bool noColor = false;
            bool exitOnFailure = false;

            // Parse arguments
            for (int i = 0; i < args.Length; i++)
            {
                var arg = args[i];
                
                if (arg == "-v" || arg == "--verbose")
                {
                    verbose = true;
                }
                else if (arg == "--variables")
                {
                    if (i + 1 < args.Length)
                    {
                        variablesFile = args[++i];
                    }
                    else
                    {
                        await Console.Error.WriteLineAsync("Error: --variables requires a file path");
                        return 1;
                    }
                }
                else if (arg == "--timeout")
                {
                    if (i + 1 < args.Length && int.TryParse(args[++i], out int timeoutValue))
                    {
                        timeout = timeoutValue;
                    }
                    else
                    {
                        await Console.Error.WriteLineAsync("Error: --timeout requires a number");
                        return 1;
                    }
                }
                else if (arg == "--no-verify-ssl")
                {
                    noVerifySsl = true;
                }
                else if (arg == "--no-color")
                {
                    noColor = true;
                }
                else if (arg == "--exit-on-failure")
                {
                    exitOnFailure = true;
                }
                else if (!arg.StartsWith("-") && httpFile == null)
                {
                    httpFile = arg;
                }
                else if (!arg.StartsWith("-"))
                {
                    await Console.Error.WriteLineAsync($"Error: Unexpected argument: {arg}");
                    return 1;
                }
                else
                {
                    await Console.Error.WriteLineAsync($"Error: Unknown option: {arg}");
                    return 1;
                }
            }

            if (httpFile == null)
            {
                await Console.Error.WriteLineAsync("Error: HTTP file path is required");
                return 1;
            }

            return await RunAsync(httpFile, verbose, variablesFile, timeout, !noVerifySsl, !noColor, exitOnFailure);
        }

        static async Task<int> RunAsync(
            string httpFile,
            bool verbose,
            string? variablesFile,
            int timeout,
            bool verifySsl,
            bool color,
            bool exitOnFailure)
        {
            try
            {
                // Check if file exists
                if (!File.Exists(httpFile))
                {
                    await Console.Error.WriteLineAsync($"Error: File not found: {httpFile}");
                    return 1;
                }

                // Load variables
                var variables = LoadVariables(variablesFile);

                // Initialize components
                var parser = new HttpParser(variables);
                using var executor = new RequestExecutor(timeout, verifySsl);
                var formatter = new OutputFormatter(color, verbose);

                // Parse HTTP file
                List<HttpRequest> requests;
                try
                {
                    requests = parser.ParseFile(httpFile);
                }
                catch (Exception ex)
                {
                    await Console.Error.WriteLineAsync($"Error parsing .http file: {ex.Message}");
                    return 1;
                }

                if (requests.Count == 0)
                {
                    await Console.Error.WriteLineAsync("No HTTP requests found in file.");
                    return 1;
                }

                // Execute requests
                var results = new List<RequestResult>();
                foreach (var request in requests)
                {
                    var result = await executor.ExecuteAsync(request);
                    results.Add(result);
                }

                // Format and display results
                string output = formatter.FormatResults(results);
                Console.WriteLine(output);

                // Exit with appropriate code
                if (exitOnFailure)
                {
                    bool failed = results.Any(r => !r.Success);
                    if (failed)
                    {
                        return 1;
                    }
                }

                return 0;
            }
            catch (Exception ex)
            {
                await Console.Error.WriteLineAsync($"Unexpected error: {ex.Message}");
                return 1;
            }
        }

        static Dictionary<string, string> LoadVariables(string? varFile)
        {
            var variables = new Dictionary<string, string>();

            if (!string.IsNullOrEmpty(varFile) && File.Exists(varFile))
            {
                foreach (string line in File.ReadAllLines(varFile))
                {
                    string trimmedLine = line.Trim();
                    if (!string.IsNullOrEmpty(trimmedLine) && 
                        !trimmedLine.StartsWith('#') && 
                        trimmedLine.Contains('='))
                    {
                        var parts = trimmedLine.Split('=', 2);
                        if (parts.Length == 2)
                        {
                            variables[parts[0].Trim()] = parts[1].Trim();
                        }
                    }
                }
            }

            return variables;
        }
    }
}
