using ExpressYourself.Api.IntegrationTests;
using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Context;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using ExpressYourself.Infrastructure.Persistence.Jobs;
using ExpressYourself.Infrastructure.Caching;

namespace ExpressYourself.Infrastructure.UnitTests.Persistence.Jobs
{
    public class IpUpdatesTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory = new();


        [Fact(DisplayName = "Updates country")]
        public async Task AllIpUpdateDb_ShouldUpdateCountry_WhenIpExistsAndCountryIsValid()
        {
            // Arrange
            using var scope = _factory.Services.CreateScope();

            var db = scope.ServiceProvider
                .GetRequiredService<ExpressYourselfDbContext>();

            var cache = scope.ServiceProvider
      .GetRequiredService<ICacheStore>();

            var cacheOptions = scope.ServiceProvider
                .GetRequiredService<CacheOptions>();

            var updater = new IpUpdate(
                db,
                cache,
                cacheOptions);

            var country = Country.CreateNewCountry(
                "GR",
                "GRC",
                "Greece");


            db.Countries.Add(country);


            var ip = Ip.CreateNewIp(
                "8.8.8.8",
                null);


            db.IpAddresses.Add(ip);

            await db.SaveChangesAsync();


            var oldIps = await db.IpAddresses
                .ToDictionaryAsync(
                    x => x.Address);


            var newIps = new List<IpInfoDto>
        {
            new(
                "8.8.8.8",
                "GR",
                "GRC",
                "Greece")
        };
            // Act
            await updater.AllIpUpdateDb(
                newIps,
                oldIps,
                CancellationToken.None);


            // Assert
            var updatedIp = await db.IpAddresses
                .FirstAsync(x => x.Address == "8.8.8.8");
            Assert.Equal(
                "GR",
                updatedIp.CountryTwoLetterCode?.Value);
        }



        [Fact(DisplayName = "Clears country")]
        public async Task AllIpUpdateDb_ShouldRemoveCountry_WhenIncomingCountryIsNull()
        {
            // Arrange
            using var scope = _factory.Services.CreateScope();

            var db = scope.ServiceProvider
                .GetRequiredService<ExpressYourselfDbContext>();
            var cache = scope.ServiceProvider
                .GetRequiredService<ICacheStore>();

            var cacheOptions = scope.ServiceProvider
                .GetRequiredService<CacheOptions>();

            var updater = new IpUpdate(
                db,
                cache,
                cacheOptions);

            var country = Country.CreateNewCountry(
                "US",
                "USA",
                "United States");
            db.Countries.Add(country);

            var ip = Ip.CreateNewIp(
                "1.1.1.1",
                country.TwoLetterCode);
            db.IpAddresses.Add(ip);

            await db.SaveChangesAsync();

            //Now i set the above Ip as an old Ip
            var oldIps = await db.IpAddresses
                .ToDictionaryAsync(
                    x => x.Address);
          
            //Incoming new Ip with status 0 so it has the other null
            var newIps = new List<IpInfoDto>
        {
            new(
                "1.1.1.1",
                null,
                null,
                null)
        };
            // Act
            await updater.AllIpUpdateDb(
                newIps,
                oldIps,
                CancellationToken.None);


            // Assert
            var updatedIp = await db.IpAddresses
                .FirstAsync(x => x.Address == "1.1.1.1");


            Assert.Null(updatedIp.CountryTwoLetterCode); //Check if the updated Ip has a null for twoLetterCode
        }


        [Fact(DisplayName = "Refreshes cache")]
        public async Task AllIpUpdateDb_ShouldRefreshCache_WithLatestIpInformation()
        {
            // Arrange
            using var scope = _factory.Services.CreateScope();

            var db = scope.ServiceProvider
                .GetRequiredService<ExpressYourselfDbContext>();
            var cache = scope.ServiceProvider
                .GetRequiredService<ICacheStore>();

            var cacheOptions = scope.ServiceProvider
                .GetRequiredService<CacheOptions>();

            var updater = new IpUpdate(
                db,
                cache,
                cacheOptions);

            var ip = Ip.CreateNewIp(
                "8.8.4.4",
                null);


            db.IpAddresses.Add(ip);

            await db.SaveChangesAsync();


            var oldIps = await db.IpAddresses
                .ToDictionaryAsync(
                    x => x.Address);


            var newInfo = new IpInfoDto(
                "8.8.4.4",
                "GR",
                "GRC",
                "Greece");


            var newIps = new List<IpInfoDto>
        {
            newInfo
        };


            // Act
            await updater.AllIpUpdateDb(
                newIps,
                oldIps,
                CancellationToken.None);


            // Assert
            var cached = cache.Get("8.8.4.4");


            Assert.NotNull(cached);
            Assert.Equal(
                "GR",
                cached!.TwoLetterCode);
        }
    }
}
