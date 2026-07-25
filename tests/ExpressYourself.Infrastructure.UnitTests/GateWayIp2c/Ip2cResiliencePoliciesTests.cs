using ExpressYourself.Infrastructure.GateWayIp2c;
using System.Net;

namespace ExpressYourself.Infrastructure.UnitTests.GateWayIp2c
{
    public class Ip2cResiliencePoliciesTests
    {
        [Fact(DisplayName = "Retries 3 times on failure (4 total attempts)")]
        public async Task Retry_OnServerError_Attempts4TimesTotal()
        {
            // Arrange: handler που αποτυγχάνει ΠΑΝΤΑ, μετράει τις κλήσεις
            var attempts = 0;
            var policy = Ip2cResiliencePolicies.Combined();

            // Act
            var result = await policy.ExecuteAsync(() =>
            {
                attempts++;
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError));
            });

            // Assert: 1 αρχική + 3 retries = 4
            Assert.Equal(4, attempts);
            Assert.Equal(HttpStatusCode.InternalServerError, result.StatusCode);
        }

        [Fact(DisplayName = "Succeeds without retry when the call works")]
        public async Task Retry_OnSuccess_AttemptsOnlyOnce()
        {
            var attempts = 0;
            var policy = Ip2cResiliencePolicies.Combined();

            var result = await policy.ExecuteAsync(() =>
            {
                attempts++;
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
            });

            Assert.Equal(1, attempts);              // κανένα retry σε επιτυχία
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        }

        [Fact(DisplayName = "Recovers when a retry succeeds")]
        public async Task Retry_FailsTwiceThenSucceeds_ReturnsSuccess()
        {
            var attempts = 0;
            var policy = Ip2cResiliencePolicies.Combined();

            var result = await policy.ExecuteAsync(() =>
            {
                attempts++;
                var status = attempts < 3
                    ? HttpStatusCode.InternalServerError   // 1η & 2η: αποτυχία
                    : HttpStatusCode.OK;                    // 3η: επιτυχία
                return Task.FromResult(new HttpResponseMessage(status));
            });

            Assert.Equal(3, attempts);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);   // το retry ΕΣΩΣΕ το call
        }
    }
}