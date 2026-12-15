using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EasyPost.Exceptions.General;
using EasyPost.Utilities.Internal;
using Xunit;

namespace EasyPost.Tests.UtilitiesTests;

public class UrlPathTest
{
    /// <summary>
    ///     Records each request line instead of sending the request, so tests see the URL that would go on the wire.
    /// </summary>
    private sealed class RecordingHandler : HttpMessageHandler
    {
        internal List<string> Requests { get; } = new();

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add($"{request.Method} {request.RequestUri!.PathAndQuery}");
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"id\":\"hook_123\",\"object\":\"Webhook\"}", Encoding.UTF8, "application/json"),
            });
        }
    }

    private static (Client, RecordingHandler) RecordingClient()
    {
        RecordingHandler handler = new();
        Client client = new(new ClientConfiguration("EZTK_dummy") { CustomHttpClient = new HttpClient(handler) });
        return (client, handler);
    }

    #region Tests

    [Fact]
    public void TestSegmentEncodesEveryValueAsOneSegment()
    {
        Assert.Equal("shp_123", UrlPath.Segment("shp_123"));
        Assert.Equal("..%2Fapi_keys", UrlPath.Segment("../api_keys"));
        Assert.Equal("a%3Fb%23c%5Cd%252e", UrlPath.Segment("a?b#c\\d%2e"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(".")]
    [InlineData("..")]
    public void TestSegmentRejectsEmptyAndDotSegments(string? value)
    {
        Assert.Throws<InvalidParameterError>(() => UrlPath.Segment(value));
    }

    [Fact]
    public async Task TestIdsCannotChangeTheRequestPath()
    {
        (Client client, RecordingHandler handler) = RecordingClient();

        await client.Webhook.Delete("../api_keys/ak_123");
        await client.Webhook.Retrieve("%2e%2e/api_keys/ak_123");
        await client.Webhook.Retrieve("../../beta/x");
        await client.Webhook.Retrieve("wh_1?x=1#frag");
        await client.Claim.Cancel("../api_keys/ak_123");

        Assert.Equal(
            new List<string>
            {
                "DELETE /v2/webhooks/..%2Fapi_keys%2Fak_123",
                "GET /v2/webhooks/%252e%252e%2Fapi_keys%2Fak_123",
                "GET /v2/webhooks/..%2F..%2Fbeta%2Fx",
                "GET /v2/webhooks/wh_1%3Fx%3D1%23frag",
                "POST /v2/claims/..%2Fapi_keys%2Fak_123/cancel",
            },
            handler.Requests);
    }

    [Fact]
    public async Task TestDotSegmentIdsAreRejectedBeforeAnyRequest()
    {
        (Client client, RecordingHandler handler) = RecordingClient();

        await Assert.ThrowsAsync<InvalidParameterError>(() => client.Webhook.Delete(".."));
        await Assert.ThrowsAsync<InvalidParameterError>(() => client.Webhook.Delete(string.Empty));

        Assert.Empty(handler.Requests);
    }

    [Fact]
    public void TestCheckSegmentsRejectsUnencodedDotSegments()
    {
        UrlPath.CheckSegments("shipments/shp_123/buy");
        Assert.Throws<InvalidParameterError>(() => UrlPath.CheckSegments("webhooks/../api_keys"));
        Assert.Throws<InvalidParameterError>(() => UrlPath.CheckSegments("webhooks/"));
    }

    #endregion
}
