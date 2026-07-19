using ExpressYourself.Application.Common.Dtos;

namespace ExpressYourself.Application
{
    public interface IDbIpStore
    {
        Task ApplyAsync(
         IpInfoUpdates info, // I created my own DTO to not confused the other had 12 refrence if you want we can talk about it.
         CancellationToken cancellationToken = default);
    }
}
