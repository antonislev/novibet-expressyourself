using Microsoft.Extensions.Logging;
using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;

namespace ExpressYourself.Application.UseCase;

public class RefreshIpsInfoUseCase : IRefreshIpsInfoUseCase
{
    private readonly IFetchAllIps _dbIpsReader;
    private readonly  IIpBatchRefresher _ipBatchRefresher;
    private readonly ILogger<RefreshIpsInfoUseCase> _log;
    private const int PageSize = 100;

    public RefreshIpsInfoUseCase(
        IIpBatchRefresher ipBatchRefresher,
        IFetchAllIps dbIpsReader,
        ILogger<RefreshIpsInfoUseCase> log)
    {
        _dbIpsReader = dbIpsReader;
        _ipBatchRefresher = ipBatchRefresher;
        _log = log;
    }

    public async Task ExecuteAsync(CancellationToken ct)
    {
        _log.LogInformation("RefreshIpsInfoJob started");

        int updatedSum = 0,
        page = 0;
        IReadOnlyList<Ip> dbIpBatch;

        while ((dbIpBatch = await _dbIpsReader.FetchPageAsync(page++, PageSize, ct)).Count > 0)
        {
            try{
                updatedSum += await _ipBatchRefresher.ProcessBatchAsync(dbIpBatch , ct);
            }catch(Exception e)
            {
                _log.LogError(e.Message);
            }
        }
        _log.LogInformation("RefreshIpsInfoJob: {Count} Ips updated", updatedSum);
    }
}