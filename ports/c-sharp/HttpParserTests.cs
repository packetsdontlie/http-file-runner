using Xunit;

namespace HttpRunner.Tests
{
    public class HttpParserTests
    {
        [Fact]
        public void ParseSimpleGetRequest()
        {
            var parser = new HttpParser();
            string content = @"GET https://api.example.com/users
Accept: application/json";

            var requests = parser.ParseContent(content);

            Assert.Single(requests);
            Assert.Equal("GET", requests[0].Method);
            Assert.Equal("https://api.example.com/users", requests[0].Url);
            Assert.Single(requests[0].Headers);
            Assert.Equal("application/json", requests[0].Headers["Accept"]);
        }

        [Fact]
        public void ParsePostRequestWithBody()
        {
            var parser = new HttpParser();
            string content = @"POST https://api.example.com/users
Content-Type: application/json

{
  ""name"": ""John Doe"",
  ""email"": ""john@example.com""
}";

            var requests = parser.ParseContent(content);

            Assert.Single(requests);
            Assert.Equal("POST", requests[0].Method);
            Assert.NotNull(requests[0].Body);
            Assert.Contains("John Doe", requests[0].Body);
        }

        [Fact]
        public void ParseMultipleRequests()
        {
            var parser = new HttpParser();
            string content = @"### Get users
GET https://api.example.com/users

### Create user
POST https://api.example.com/users
Content-Type: application/json

{}";

            var requests = parser.ParseContent(content);

            Assert.Equal(2, requests.Count);
            Assert.Equal("Get users", requests[0].Name);
            Assert.Equal("GET", requests[0].Method);
            Assert.Equal("Create user", requests[1].Name);
            Assert.Equal("POST", requests[1].Method);
        }

        [Fact]
        public void SubstituteVariables()
        {
            var variables = new Dictionary<string, string>
            {
                { "base_url", "https://api.example.com" },
                { "api_key", "secret123" }
            };
            var parser = new HttpParser(variables);
            string content = @"GET {{base_url}}/users
Authorization: Bearer {{api_key}}";

            var requests = parser.ParseContent(content);

            Assert.Single(requests);
            Assert.Equal("https://api.example.com/users", requests[0].Url);
            Assert.Equal("Bearer secret123", requests[0].Headers["Authorization"]);
        }

        [Fact]
        public void IgnoreComments()
        {
            var parser = new HttpParser();
            string content = @"# This is a comment
GET https://api.example.com/users
# Another comment
Accept: application/json";

            var requests = parser.ParseContent(content);

            Assert.Single(requests);
            Assert.Equal("GET", requests[0].Method);
            Assert.Single(requests[0].Headers);
        }
    }
}

