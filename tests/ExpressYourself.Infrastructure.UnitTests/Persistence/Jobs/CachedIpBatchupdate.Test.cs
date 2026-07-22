using ExpressYourself.Api.IntegrationTests;
using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Caching;
using ExpressYourself.Infrastructure.Context;
using ExpressYourself.Infrastructure.Persistence.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace ExpressYourself.Infrastructure.UnitTests.Persistence.Jobs
{
    public class CachedIpBatchUpdateTests : IDisposable
    {
        private readonly ApiFactory _factory = new();

        public void Dispose() => _factory.Dispose();

        [Fact(DisplayName = "Overwrites stale cache entry after DB commit")]
        public async Task UpdateBatch_OverwritesStaleCacheEntry_WithFreshValue()
        {
            // Arrange
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider
                .GetRequiredService<ExpressYourselfDbContext>();
            var cache = scope.ServiceProvider
                .GetRequiredService<ICacheStore>();
            var cacheOptions = scope.ServiceProvider
                .GetRequiredService<CacheOptions>();

            var us = Country.CreateNewCountry("US", "USA", "United States");
            db.Countries.Add(us);
            db.IpAddresses.Add(Ip.CreateNewIp("9.9.9.9", us.TwoLetterCode));
            await db.SaveChangesAsync();
            db.ChangeTracker.Clear();

            // Seed a STALE entry so the assertion proves an overwrite,
            // not a first write.
            var stale = new IpInfoDto("9.9.9.9", "US", "USA", "United States");
            cache.Set("9.9.9.9", stale, cacheOptions.PositiveTtl);

            var sut = new CachedIpBatchUpdate(
                new DbIpBatchUpdate(db),
                cache,
                cacheOptions);

            var batch = new List<IpInfoDto>
            {
                new("9.9.9.9", "GR", "GRC", "Greece"),
            };

            // Act
            await sut.UpdateBatch(batch, CancellationToken.None);

            // Assert — cache serves the fresh value
            var cached = cache.Get("9.9.9.9");
            Assert.NotNull(cached);
            Assert.Equal("GR", cached!.TwoLetterCode);

            // and the DB agrees
            var updatedIp = await db.IpAddresses
                .FirstAsync(x => x.Address == "9.9.9.9");
            Assert.Equal("GR", updatedIp.CountryTwoLetterCode?.Value);
        }

        [Fact(DisplayName = "Null-country DTO: row deleted, cached as known-unknown")]
        public async Task UpdateBatch_NullCountryDto_DeletesRow_AndCachesNegative()
        {
            // Arrange
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider
                .GetRequiredService<ExpressYourselfDbContext>();
            var cache = scope.ServiceProvider
                .GetRequiredService<ICacheStore>();
            var cacheOptions = scope.ServiceProvider
                .GetRequiredService<CacheOptions>();

            var us = Country.CreateNewCountry("US", "USA", "United States");
            db.Countries.Add(us);
            db.IpAddresses.Add(Ip.CreateNewIp("10.10.10.10", us.TwoLetterCode));
            await db.SaveChangesAsync();
            db.ChangeTracker.Clear();

            var sut = new CachedIpBatchUpdate(
                new DbIpBatchUpdate(db),
                cache,
                cacheOptions);

            var batch = new List<IpInfoDto>
            {
                new("10.10.10.10", null, null, null), // status 0 → delete
            };

            // Act
            await sut.UpdateBatch(batch, CancellationToken.None);

            // Assert — DB row is gone
            var deleted = await db.IpAddresses
                .FirstOrDefaultAsync(x => x.Address == "10.10.10.10");
            Assert.Null(deleted);

            // cache holds the null-country DTO (negative entry), consistent
            // with the DB saying "no such row"
            var cached = cache.Get("10.10.10.10");
            Assert.NotNull(cached);
            Assert.Null(cached!.TwoLetterCode);
        }
    }

    // Pure unit tests: the decorator's job is orchestration (inner first,
    // right TTL, nothing cached on failure) — mocks are the right tool here.
    public class CachedIpBatchUpdateMockedTests
    {
        private static CacheOptions Options() => new()
        {
            PositiveTtl = TimeSpan.FromHours(24),
            NegativeTtl = TimeSpan.FromMinutes(5),
        };

        [Fact(DisplayName = "Calls inner first, then caches with positive TTL")]
        public async Task UpdateBatch_KnownCountry_InnerThenCache_PositiveTtl()
        {
            // Arrange
            var inner = new Mock<IIpBatchUpdate>();
            var cache = new Mock<ICacheStore>();
            var options = Options();

            var callOrder = new List<string>();
            inner.Setup(i => i.UpdateBatch(
                    It.IsAny<IReadOnlyList<IpInfoDto>>(),
                    It.IsAny<CancellationToken>()))
                .Callback(() => callOrder.Add("db"))
                .Returns(Task.CompletedTask);
            cache.Setup(c => c.Set(
                    It.IsAny<string>(),
                    It.IsAny<IpInfoDto>(),
                    It.IsAny<TimeSpan>()))
                .Callback(() => callOrder.Add("cache"));

            var sut = new CachedIpBatchUpdate(inner.Object, cache.Object, options);
            var dto = new IpInfoDto("9.9.9.9", "GR", "GRC", "Greece");

            // Act
            await sut.UpdateBatch(new List<IpInfoDto> { dto }, CancellationToken.None);

            // Assert — DB commit strictly before any cache write
            Assert.Equal(new[] { "db", "cache" }, callOrder);
            cache.Verify(c => c.Set("9.9.9.9", dto, options.PositiveTtl), Times.Once);
        }

        [Fact(DisplayName = "Null-country DTO gets negative TTL")]
        public async Task UpdateBatch_NullCountry_UsesNegativeTtl()
        {
            // Arrange
            var inner = new Mock<IIpBatchUpdate>();
            var cache = new Mock<ICacheStore>();
            var options = Options();

            var sut = new CachedIpBatchUpdate(inner.Object, cache.Object, options);
            var dto = new IpInfoDto("10.10.10.10", null, null, null);

            // Act
            await sut.UpdateBatch(new List<IpInfoDto> { dto }, CancellationToken.None);

            // Assert
            cache.Verify(c => c.Set("10.10.10.10", dto, options.NegativeTtl), Times.Once);
        }

        [Fact(DisplayName = "Inner failure means nothing is cached")]
        public async Task UpdateBatch_InnerThrows_CacheNeverTouched()
        {
            // Arrange
            var inner = new Mock<IIpBatchUpdate>();
            var cache = new Mock<ICacheStore>();

            inner.Setup(i => i.UpdateBatch(
                    It.IsAny<IReadOnlyList<IpInfoDto>>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DbUpdateException("boom"));

            var sut = new CachedIpBatchUpdate(inner.Object, cache.Object, Options());
            var batch = new List<IpInfoDto> { new("9.9.9.9", "GR", "GRC", "Greece") };

            // Act + Assert
            await Assert.ThrowsAsync<DbUpdateException>(
                () => sut.UpdateBatch(batch, CancellationToken.None));

            cache.Verify(c => c.Set(
                    It.IsAny<string>(),
                    It.IsAny<IpInfoDto>(),
                    It.IsAny<TimeSpan>()),
                Times.Never);
        }
    }
}