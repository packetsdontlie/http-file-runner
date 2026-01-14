using System.CommandLine;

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
            var httpFileArgument = new Argument<string>(
                name: "httpFile",
                description: "Path to .http file to execute");

            var verboseOption = new Option<bool>(
                aliases: new[] { "-v", "--verbose" },
                description: "Show verbose output including response bodies");

            var variablesOption = new Option<string?>(
                aliases: new[] { "--variables" },
                description: "Path to variables file (KEY=VALUE format)");

            var timeoutOption = new Option<int>(
                aliases: new[] { "--timeout" },
                getDefaultValue: () => 30,
                description: "Request timeout in seconds (default: 30)");

            var noVerifySslOption = new Option<bool>(
                aliases: new[] { "--no-verify-ssl" },
                description: "Disable SSL certificate verification");

            var noColorOption = new Option<bool>(
                aliases: new[] { "--no-color" },
                description: "Disable colored output");

            var exitOnFailureOption = new Option<bool>(
                aliases: new[] { "--exit-on-failure" },
                description: "Exit with non-zero code if any request fails");

            var rootCommand = new RootCommand("Execute .http files and test APIs")
            {
                httpFileArgument,
                verboseOption,
                variablesOption,
                timeoutOption,
                noVerifySslOption,
                noColorOption,
                exitOnFailureOption
            };

            rootCommand.SetHandler(async (httpFile, verbose, variables, timeout, noVerifySsl, noColor, exitOnFailure) =>
            {
                await RunAsync(httpFile, verbose, variables, timeout, !noVerifySsl, !noColor, exitOnFailure);
            },
            httpFileArgument, verboseOption, variablesOption, timeoutOption, noVerifySslOption, noColorOption, exitOnFailureOption);

            return await rootCommand.InvokeAsync(args);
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

