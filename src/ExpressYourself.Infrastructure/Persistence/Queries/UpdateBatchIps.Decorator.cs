// using ExpressYourself.Application.Abstractions;
// using ExpressYourself.Application.Dtos;
// using ExpressYourself.Application.Caching;

// namespace ExpressYourself.Infrastructure.Persistence.Jobs
// {
//     public class CachedIpBatchUpdate : IIpBatchUpdate
//     {
//         private readonly IIpBatchUpdate _inner;
//         private readonly ICacheStore _cache;
//         private readonly CacheOptions _cacheOptions;

//         public CachedIpBatchUpdate(
//             IIpBatchUpdate inner,
//             ICacheStore cache,
//             CacheOptions cacheOptions)
//         {
//             _inner = inner;
//             _cache = cache;
//             _cacheOptions = cacheOptions;
//         }

//         public async Task UpdateBatch(IReadOnlyList<IpInfoDto> batchIpsRequest, CancellationToken ct)
//         {
//             await _inner.UpdateBatch(batchIpsRequest, ct);

//             foreach (var ip in batchIpsRequest)
//             {
//                 var ttl = ip.TwoLetterCode is null
//                     ? _cacheOptions.NegativeTtl
//                     : _cacheOptions.PositiveTtl;
//                 _cache.Set(ip.Address, ip, ttl);
//             }
//         }
//     }
// }