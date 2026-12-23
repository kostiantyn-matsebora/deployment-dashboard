using System.Net;

using Dashboard.Fetcher.GitHub;
using Dashboard.Fetcher.GitHub.Graph;
using Dashboard.Fetcher.GitHub.RateLimit;

using Microsoft.Extensions.Logging.Abstractions;

namespace Dashboard.Fetcher.Tests.Graph;

/// <summary>Artifact lookup must not depend on the artifact sitting on the first page (issue #512).</summary>
public sealed class WorkflowGraphCacheArtifactTests
{
    [Fact]
    public async Task ArtifactLookup_FiltersByNameOnTheServer()
    {
        var handler = new RecordingHandler();
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://api.github.com") };
        var budget = await RateLimitBudget.CreateAsync(
            http, configuredLimit: 5000, budgetPct: 100,
            NullLogger<RateLimitBudget>.Instance, default);
        handler.Calls.Clear();

        await new WorkflowGraphCache().GetOrFetchArtifactAsync(
            "acme", "api", 7, "version prod&eu", new GithubClient(http, budget), default);

        Assert.Equal(
            "/repos/acme/api/actions/runs/7/artifacts?per_page=100&name=version%20prod%26eu",
            Assert.Single(handler.Calls));
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        public List<string> Calls { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls.Add(request.RequestUri!.PathAndQuery);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        }
    }
}
