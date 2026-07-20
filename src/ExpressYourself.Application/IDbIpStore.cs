using ExpressYourself.Application.Common.Dtos;

namespace ExpressYourself.Application
{
    public interface IDbIpStore
    {
        Task ApplyAsync(
         IpInfoUpdatesDto info, // I created my own DTO to not confused the other DTO it had 12 refrence if you want we can talk about it.
         CancellationToken cancellationToken = default);
    }
}
