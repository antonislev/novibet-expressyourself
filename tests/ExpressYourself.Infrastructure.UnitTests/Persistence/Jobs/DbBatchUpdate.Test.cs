using ExpressYourself.Api.IntegrationTests;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Context;
using ExpressYourself.Infrastructure.Persistence.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ExpressYourself.Infrastructure.UnitTests.Persistence.Jobs
{
    public class DbIpBatchUpdateTests : IDisposable
    {
        private readonly ApiFactory _factory = new();

        public void Dispose() => _factory.Dispose();

        [Fact(DisplayName = "Creates new country once and updates IPs")]
        public async Task UpdateBatch_WhenCountryMissing_CreatesItOnce_AndUpdatesIps()
        {
            // Arrange
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider
                .GetRequiredService<ExpressYourselfDbContext>();

            db.IpAddresses.Add(Ip.CreateNewIp("5.5.5.5", null));
            db.IpAddresses.Add(Ip.CreateNewIp("6.6.6.6", null));
            await db.SaveChangesAsync();
            db.ChangeTracker.Clear(); // Update()/Remove() need no tracked twins

            var sut = new DbIpBatchUpdate(db);

            var batch = new List<IpInfoDto>
            {
                new("5.5.5.5", "FR", "FRA", "France"),
                new("6.6.6.6", "FR", "FRA", "France"), // same missing country twice
            };

            // Act
            await sut.UpdateBatch(batch, CancellationToken.None);

            // Assert — dedup guard: exactly one France row
            var franceCount = await db.Countries
                .CountAsync(c => c.TwoLetterCode.Value == "FR");
            Assert.Equal(1, franceCount);

            var ip1 = await db.IpAddresses.FirstAsync(x => x.Address == "5.5.5.5");
            var ip2 = await db.IpAddresses.FirstAsync(x => x.Address == "6.6.6.6");
            Assert.Equal("FR", ip1.CountryTwoLetterCode?.Value);
            Assert.Equal("FR", ip2.CountryTwoLetterCode?.Value);
        }

        [Fact(DisplayName = "Does not duplicate an existing country")]
        public async Task UpdateBatch_WhenCountryExists_DoesNotCreateAnother()
        {
            // Arrange
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider
                .GetRequiredService<ExpressYourselfDbContext>();

            db.Countries.Add(Country.CreateNewCountry("GR", "GRC", "Greece"));
            db.IpAddresses.Add(Ip.CreateNewIp("7.7.7.7", null));
            await db.SaveChangesAsync();
            db.ChangeTracker.Clear();

            var countriesBefore = await db.Countries.CountAsync();
            var sut = new DbIpBatchUpdate(db);

            var batch = new List<IpInfoDto>
            {
                new("7.7.7.7", "GR", "GRC", "Greece"),
            };

            // Act
            await sut.UpdateBatch(batch, CancellationToken.None);

            // Assert
            Assert.Equal(countriesBefore, await db.Countries.CountAsync());

            var updatedIp = await db.IpAddresses.FirstAsync(x => x.Address == "7.7.7.7");
            Assert.Equal("GR", updatedIp.CountryTwoLetterCode?.Value);
        }

        [Fact(DisplayName = "Deletes IP when incoming country is null")]
        public async Task UpdateBatch_NullCountryDto_DeletesIpRow()
        {
            // Arrange
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider
                .GetRequiredService<ExpressYourselfDbContext>();

            var us = Country.CreateNewCountry("US", "USA", "United States");
            db.Countries.Add(us);
            db.IpAddresses.Add(Ip.CreateNewIp("10.10.10.10", us.TwoLetterCode));
            db.IpAddresses.Add(Ip.CreateNewIp("11.11.11.11", us.TwoLetterCode));
            await db.SaveChangesAsync();
            db.ChangeTracker.Clear();

            var sut = new DbIpBatchUpdate(db);

            // One DTO deletes, one updates — same batch, both paths exercised
            var batch = new List<IpInfoDto>
            {
                new("10.10.10.10", null, null, null),        // status 0 → delete
                new("11.11.11.11", "US", "USA", "United States"),
            };

            // Act
            await sut.UpdateBatch(batch, CancellationToken.None);

            // Assert — the null-country row is gone
            var deleted = await db.IpAddresses
                .FirstOrDefaultAsync(x => x.Address == "10.10.10.10");
            Assert.Null(deleted);

            // and the sibling row survived, untouched by the delete path
            var kept = await db.IpAddresses
                .FirstOrDefaultAsync(x => x.Address == "11.11.11.11");
            Assert.NotNull(kept);
            Assert.Equal("US", kept!.CountryTwoLetterCode?.Value);
        }
    }
}