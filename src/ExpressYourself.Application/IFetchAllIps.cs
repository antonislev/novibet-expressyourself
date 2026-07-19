using ExpressYourself.Domain.Entities;

namespace ExpressYourself.Application
{
    public interface IFetchAllIps
    {
        Task<IReadOnlyList<Ip>> FetchPageAsync(
        int page,
        int pageSize,  //For pagination
        CancellationToken cancellationToken = default);
    }
}
