// File manually added for the WaitForCompletion helpers. Stainless does not generate it.
// See CONTRIBUTING.md ("Modifying/Adding code").

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using LlamaCloud;
using LlamaCloud.Exceptions;

namespace LlamaCloud.Tests;

public class WaitForCompletionTest
{
    const string JobID = "job-1";

    // No delay between requests, so a wait takes as long as the fake API's answers.
    static readonly PollingOptions NoDelay = new()
    {
        Interval = TimeSpan.Zero,
        MaxInterval = TimeSpan.Zero,
        Timeout = TimeSpan.FromSeconds(10),
    };

    static readonly char[] _ampersand = ['&'];
    static readonly char[] _equals = ['='];

    [Theory]
    [InlineData("parse", "RUNNING", "COMPLETED")]
    [InlineData("extract", "RUNNING", "COMPLETED")]
    [InlineData("classify", "RUNNING", "COMPLETED")]
    [InlineData("split", "processing", "completed")]
    public async Task JobEndIsReadFromTheHeldRequest(string product, string running, string done)
    {
        var api = new FakeApi().On(
            CompletionPath(product),
            Answer(Job(product, running)),
            Answer(Job(product, done))
        );

        var status = await Wait(product, api, NoDelay, TestContext.Current.CancellationToken);

        Assert.Equal(done, status);
        Assert.Equal(2, api.Requests(CompletionPath(product)).Count);
        Assert.Empty(api.Requests(JobPath(product)));
        Assert.True(HoldSeconds(api.Requests(CompletionPath(product))[0]) > 0);
    }

    [Fact]
    public async Task ParseWaitSendsTheCallersQueryToTheHeldRequest()
    {
        var api = new FakeApi().On(CompletionPath("parse"), Answer(Job("parse", "COMPLETED")));

        await Client(api)
            .Parsing.WaitForCompletion(
                JobID,
                new() { Expand = ["text", "markdown"] },
                NoDelay,
                TestContext.Current.CancellationToken
            );

        List<string> expected = ["text", "markdown"];
        Assert.Equal(expected, QueryValues(api.Requests(CompletionPath("parse"))[0], "expand"));
    }

    [Fact]
    public async Task NotFoundOnTheCompletionRouteFallsBackToPlainPolling()
    {
        var api = new FakeApi()
            .On(
                CompletionPath("parse"),
                Answer(HttpStatusCode.NotFound, "{\"detail\":\"Not Found\"}")
            )
            .On(
                JobPath("parse"),
                Answer(Job("parse", "RUNNING")),
                Answer(Job("parse", "COMPLETED"))
            );

        var status = await Wait("parse", api, NoDelay, TestContext.Current.CancellationToken);

        Assert.Equal("COMPLETED", status);
        // One try on the route, then only plain polling.
        Assert.Single(api.Requests(CompletionPath("parse")));
        Assert.Equal(2, api.Requests(JobPath("parse")).Count);
    }

    [Theory]
    [InlineData("parse", "FAILED")]
    [InlineData("parse", "CANCELLED")]
    [InlineData("extract", "FAILED")]
    [InlineData("extract", "CANCELLED")]
    [InlineData("classify", "FAILED")]
    [InlineData("classify", "CANCELLED")]
    [InlineData("split", "failed")]
    [InlineData("split", "cancelled")]
    public async Task FailedOrCancelledJobThrows(string product, string status)
    {
        var api = new FakeApi().On(CompletionPath(product), Answer(Job(product, status, "boom")));

        var e = await Assert.ThrowsAsync<LlamaCloudPollingException>(() =>
            Wait(product, api, NoDelay, TestContext.Current.CancellationToken)
        );

        Assert.Equal(JobID, e.JobID);
        Assert.Equal(status, e.Status);
        Assert.Equal("boom", e.ErrorMessage);
        Assert.Contains("boom", e.Message);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task RunningJobEndsTheWaitAtTheBudget(bool completionRouteWorks)
    {
        var api = new FakeApi().On(JobPath("parse"), Answer(Job("parse", "RUNNING")));
        if (completionRouteWorks)
        {
            api.On(CompletionPath("parse"), Answer(Job("parse", "RUNNING")));
        }
        // Every delay between requests is longer than the whole budget.
        var options = new PollingOptions
        {
            Interval = TimeSpan.FromSeconds(3),
            MaxInterval = TimeSpan.FromSeconds(3),
            Timeout = TimeSpan.FromSeconds(1.5),
        };
        var clock = Stopwatch.StartNew();

        var e = await Assert.ThrowsAsync<LlamaCloudPollingTimeoutException>(() =>
            Wait("parse", api, options, TestContext.Current.CancellationToken)
        );

        Assert.Equal(JobID, e.JobID);
        Assert.True(clock.Elapsed < TimeSpan.FromSeconds(2.5), $"Waited {clock.Elapsed}.");
        // No held request goes out with less than a second of the budget left.
        Assert.All(
            api.Requests(CompletionPath("parse")),
            uri => Assert.True(HoldSeconds(uri) >= 1, $"Held {HoldSeconds(uri)}s.")
        );
    }

    [Fact]
    public async Task InfiniteTimeoutWaitsWithoutABudget()
    {
        var api = new FakeApi().On(
            CompletionPath("parse"),
            Answer(Job("parse", "RUNNING")),
            Answer(Job("parse", "COMPLETED"))
        );
        var options = NoDelay with { Timeout = Timeout.InfiniteTimeSpan };

        var status = await Wait("parse", api, options, TestContext.Current.CancellationToken);

        Assert.Equal("COMPLETED", status);
        // Held requests keep their 25 s cap.
        Assert.All(
            api.Requests(CompletionPath("parse")),
            uri => Assert.Equal(25.0, HoldSeconds(uri))
        );
    }

    [Theory]
    [InlineData("Interval")]
    [InlineData("MaxInterval")]
    [InlineData("Timeout")]
    public async Task NegativeOptionIsRejectedBeforeAnyRequest(string option)
    {
        var api = new FakeApi();
        var negative = TimeSpan.FromSeconds(-1);
        var options = option switch
        {
            "Interval" => NoDelay with { Interval = negative },
            "MaxInterval" => NoDelay with { MaxInterval = negative },
            _ => NoDelay with { Timeout = negative },
        };

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            Wait("parse", api, options, TestContext.Current.CancellationToken)
        );

        Assert.Empty(api.Requests(CompletionPath("parse")));
        Assert.Empty(api.Requests(JobPath("parse")));
    }

    [Fact]
    public async Task CancelledWaitThrowsWithoutFallingBack()
    {
        var api = new FakeApi().On(CompletionPath("parse"), Hang);
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(
            TestContext.Current.CancellationToken
        );
        cts.CancelAfter(TimeSpan.FromMilliseconds(100));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Wait("parse", api, NoDelay, cts.Token)
        );

        Assert.Empty(api.Requests(JobPath("parse")));
    }

    static LlamaCloudClient Client(FakeApi api) =>
        new()
        {
            HttpClient = new HttpClient(api),
            BaseUrl = "http://localhost",
            ApiKey = "test",
        };

    /// <summary>Waits on the product's helper and returns the final job status.</summary>
    static async Task<string> Wait(
        string product,
        FakeApi api,
        PollingOptions options,
        CancellationToken cancellationToken
    )
    {
        var client = Client(api);
        return product switch
        {
            "parse" => (
                await client.Parsing.WaitForCompletion(JobID, null, options, cancellationToken)
            ).Job.Status.Raw(),
            "extract" => (
                await client.Extract.WaitForCompletion(JobID, null, options, cancellationToken)
            ).Status,
            "classify" => (
                await client.Classify.WaitForCompletion(JobID, null, options, cancellationToken)
            ).Status.Raw(),
            "split" => (
                await client.Split.WaitForCompletion(JobID, null, options, cancellationToken)
            ).Status,
            _ => throw new ArgumentOutOfRangeException(nameof(product)),
        };
    }

    static string JobPath(string product) =>
        product switch
        {
            "parse" => "/api/v2/parse/" + JobID,
            "extract" => "/api/v2/extract/" + JobID,
            "classify" => "/api/v2/classify/" + JobID,
            "split" => "/api/v1/split/jobs/" + JobID,
            _ => throw new ArgumentOutOfRangeException(nameof(product)),
        };

    static string CompletionPath(string product) => JobPath(product) + "/completion";

    /// <summary>A job body as the product's GET route returns it. Parse wraps the job.</summary>
    static string Job(string product, string status, string? error = null)
    {
        var job = new Dictionary<string, object?>
        {
            ["id"] = JobID,
            ["project_id"] = "prj-1",
            ["status"] = status,
            ["error_message"] = error,
        };
        return JsonSerializer.Serialize(
            product == "parse" ? new Dictionary<string, object?> { ["job"] = job } : job
        );
    }

    static Func<CancellationToken, Task<HttpResponseMessage>> Answer(string body) =>
        Answer(HttpStatusCode.OK, body);

    static Func<CancellationToken, Task<HttpResponseMessage>> Answer(
        HttpStatusCode code,
        string body
    ) =>
        _ =>
            Task.FromResult(
                new HttpResponseMessage(code)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/json"),
                }
            );

    /// <summary>Holds the request until it is cancelled.</summary>
    static async Task<HttpResponseMessage> Hang(CancellationToken cancellationToken)
    {
        await Task.Delay(Timeout.Infinite, cancellationToken);
        throw new InvalidOperationException("The request was not cancelled.");
    }

    static double HoldSeconds(Uri uri) =>
        double.Parse(QueryValues(uri, "timeout_seconds").Single(), CultureInfo.InvariantCulture);

    static List<string> QueryValues(Uri uri, string key) =>
        [
            .. uri
                .Query.TrimStart('?')
                .Split(_ampersand, StringSplitOptions.RemoveEmptyEntries)
                .Select(pair => pair.Split(_equals, 2))
                .Where(parts => Uri.UnescapeDataString(parts[0]) == key)
                .Select(parts => Uri.UnescapeDataString(parts.Length > 1 ? parts[1] : "")),
        ];

    /// <summary>
    /// Answers each request path from its own list of answers, repeating the last one, and
    /// records every request. A path without answers gets a 404.
    /// </summary>
    sealed class FakeApi : HttpMessageHandler
    {
        readonly Dictionary<string, Func<CancellationToken, Task<HttpResponseMessage>>[]> _answers =
            new();
        readonly List<Uri> _requests = new();

        public FakeApi On(
            string path,
            params Func<CancellationToken, Task<HttpResponseMessage>>[] answers
        )
        {
            _answers[path] = answers;
            return this;
        }

        public List<Uri> Requests(string path) =>
            [.. _requests.Where(uri => uri.AbsolutePath == path)];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            var uri = request.RequestUri!;
            var asked = Requests(uri.AbsolutePath).Count;
            _requests.Add(uri);
            if (!_answers.TryGetValue(uri.AbsolutePath, out var answers))
            {
                return Answer(HttpStatusCode.NotFound, "{\"detail\":\"Not Found\"}")(
                    cancellationToken
                );
            }
            return answers[Math.Min(asked, answers.Length - 1)](cancellationToken);
        }
    }
}
