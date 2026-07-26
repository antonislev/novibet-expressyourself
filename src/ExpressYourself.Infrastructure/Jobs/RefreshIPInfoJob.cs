using Quartz;
using ExpressYourself.Application.Abstractions;

[DisallowConcurrentExecution]
public class RefreshIpsInfoQuartzJob : IJob
{
    private readonly IRefreshIpsInfoUseCase _useCase;

    public RefreshIpsInfoQuartzJob(IRefreshIpsInfoUseCase useCase)
    {
        _useCase = useCase;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        await _useCase.ExecuteAsync(context.CancellationToken);
    }
}