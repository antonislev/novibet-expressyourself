using System.Net;
//the Fake network

namespace ExpressYourself.Api.IntegrationTests;

public sealed class Ip2cStubHandler : HttpMessageHandler
{
    private int _calls;
    public int Calls => _calls;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        Interlocked.Increment(ref _calls);
        var ip = request.RequestUri!.AbsolutePath.Trim('/');
        var body = ip switch
        {
            "8.8.8.8" => "1;US;USA;United States",  // found   → 200
            "203.0.113.7" => "1;GR;GRC;Greece",     // found   → persisted, 2nd call from DB
            "10.0.0.1" => "2;;;",                    // unknown → 404
            "1.2.3.4" => "0;;;",                    // status 0 → 502
            _ => "2;;;",
        };
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) });
    }
}