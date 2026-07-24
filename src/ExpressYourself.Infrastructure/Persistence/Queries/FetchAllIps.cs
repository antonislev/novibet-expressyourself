using ExpressYourself.Application;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ExpressYourself.Infrastructure.Persistence.Queries
{
    public class FetchAllIps : IFetchAllIps
    {
        private readonly ExpressYourselfDbContext _dbContext;

        public FetchAllIps(ExpressYourselfDbContext dbContext)
        {
            _dbContext = dbContext; 
        }

        public async Task<IReadOnlyList<Ip>> FetchPageAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
        {
            return await _dbContext.IpAddresses
                .AsNoTracking()
                .AsNoTracking()
                .OrderBy(ip => ip.Address)
                 .Skip(page * pageSize)
                  .Take(pageSize)
                  .ToListAsync(cancellationToken);
        }
    }
}
