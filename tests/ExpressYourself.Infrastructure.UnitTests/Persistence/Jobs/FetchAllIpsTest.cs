
using ExpressYourself.Api.IntegrationTests;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using ExpressYourself.Infrastructure.Context;
using Microsoft.Extensions.DependencyInjection;

namespace ExpressYourself.Infrastructure.UnitTests.Persistence.Jobs
{
    public class FetchAllIpsTest : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public FetchAllIpsTest(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact(DisplayName = "FetchAllIps Test InMemory Tets")]
        public async Task FetchPageAsync_Collect_AllIpsFromDbAndPageSizeTest()
        {
            // Arrange
            using var scope = _factory.Services.CreateScope();

            var db = scope.ServiceProvider
                .GetRequiredService<ExpressYourselfDbContext>();


            var ips = new[]
            {
            Ip.CreateNewIp("123.12.34.112", CountryTwoLetterCode.Create("CN")),
            Ip.CreateNewIp("123.12.34.120", CountryTwoLetterCode.Create("CN")),
            Ip.CreateNewIp("123.23.45.100", CountryTwoLetterCode.Create("VN")),
            Ip.CreateNewIp("203.23.45.100", CountryTwoLetterCode.Create("AU")),
            Ip.CreateNewIp("203.23.45.101", CountryTwoLetterCode.Create("AU")),
            Ip.CreateNewIp("203.23.45.102", CountryTwoLetterCode.Create("AU")),
            Ip.CreateNewIp("203.23.45.103", CountryTwoLetterCode.Create("AU")),
            Ip.CreateNewIp("203.23.46.103", CountryTwoLetterCode.Create("AU")),
            Ip.CreateNewIp("203.24.46.103", CountryTwoLetterCode.Create("AU")),
            Ip.CreateNewIp("204.24.46.101", CountryTwoLetterCode.Create("US")),
            Ip.CreateNewIp("204.24.46.102", CountryTwoLetterCode.Create("US")),
            Ip.CreateNewIp("204.24.46.103", CountryTwoLetterCode.Create("US"))
        };


            db.IpAddresses.AddRange(ips);

            await db.SaveChangesAsync();


            var sut = new FetchAllIps(db);


            // Act
            var firstPage = await sut.FetchPageAsync(
                page: 0,
                pageSize: 10);

            var secondPage = await sut.FetchPageAsync(
                page: 1,
                pageSize: 10);


            // Assert
            Assert.Equal(10, firstPage.Count);

            Assert.Equal("123.12.34.112", firstPage[0].Address);
            Assert.Equal("204.24.46.101", firstPage[9].Address);


            Assert.Equal(2, secondPage.Count);

            Assert.Equal("204.24.46.102", secondPage[0].Address);
            Assert.Equal("204.24.46.103", secondPage[1].Address);

        }
        [Fact (DisplayName = "Assert Empty result after limit page")]
        public async Task FetchPageAsync_WhenPageDoesNotExist_ReturnsEmptyList()
        {
            using var scope = _factory.Services.CreateScope();

            var db = scope.ServiceProvider
                .GetRequiredService<ExpressYourselfDbContext>();


            var ips = new[]
            {
        Ip.CreateNewIp("123.12.34.112", CountryTwoLetterCode.Create("CN")),
        Ip.CreateNewIp("123.12.34.120", CountryTwoLetterCode.Create("CN")),
        Ip.CreateNewIp("123.23.45.100", CountryTwoLetterCode.Create("VN")),
        Ip.CreateNewIp("203.23.45.100", CountryTwoLetterCode.Create("AU")),
        Ip.CreateNewIp("203.23.45.101", CountryTwoLetterCode.Create("AU")),
        Ip.CreateNewIp("203.23.45.102", CountryTwoLetterCode.Create("AU")),
        Ip.CreateNewIp("203.23.45.103", CountryTwoLetterCode.Create("AU")),
        Ip.CreateNewIp("203.23.46.103", CountryTwoLetterCode.Create("AU")),
        Ip.CreateNewIp("203.24.46.103", CountryTwoLetterCode.Create("AU")),
        Ip.CreateNewIp("204.24.46.101", CountryTwoLetterCode.Create("US")),
        Ip.CreateNewIp("204.24.46.102", CountryTwoLetterCode.Create("US")),
        Ip.CreateNewIp("204.24.46.103", CountryTwoLetterCode.Create("US"))
    };

            db.IpAddresses.AddRange(ips);

            await db.SaveChangesAsync();


            var sut = new FetchAllIps(db);


            var result = await sut.FetchPageAsync(
                page: 2,
                pageSize: 10);


            Assert.Empty(result);
        
     }
   }
}
