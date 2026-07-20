using Xunit;

namespace ExpressYourself.Api.IntegrationTests;

/// A [Fact] that only runs when RUN_EXTERNAL_TESTS=1; otherwise reported as skipped.
public sealed class ExternalFactAttribute : FactAttribute
{
    public ExternalFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("RUN_EXTERNAL_TESTS") != "1")
            Skip = "Hits the live ip2c.org — set RUN_EXTERNAL_TESTS=1 to run.";
    }
}