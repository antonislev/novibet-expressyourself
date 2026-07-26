using Microsoft.Extensions.Logging;
using Moq;
using ExpressYourself.Application.UseCase;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;

namespace ExpressYourself.Application.Tests.UseCase;

public class RefreshIpsInfoUseCaseTests
{
    private const int ExpectedPageSize = 100;

    private readonly Mock<IFetchAllIps> _mockDbReader = new();
    private readonly Mock<IIpBatchRefresher> _mockRefresher = new();
    private readonly Mock<ILogger<RefreshIpsInfoUseCase>> _mockLogger = new();
    private readonly RefreshIpsInfoUseCase _useCase;

    public RefreshIpsInfoUseCaseTests()
    {
        _useCase = new RefreshIpsInfoUseCase(
            _mockRefresher.Object,
            _mockDbReader.Object,
            _mockLogger.Object);
    }

    private static Ip AnIp(string address) =>
        Ip.CreateNewIp(address, CountryTwoLetterCode.Create("GR"));

    /// <summary>Returns the given pages in order, then an empty page to stop the loop.</summary>
    private void SetupPages(params IReadOnlyList<Ip>[] pages)
    {
        var seq = _mockDbReader.SetupSequence(x =>
            x.FetchPageAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()));

        foreach (var page in pages)
            seq = seq.ReturnsAsync(page);

        seq.ReturnsAsync(Array.Empty<Ip>());
    }

    [Fact]
    public async Task ExecuteAsync__FirstPageEmpty__NeverCallsRefresher()
    {
        SetupPages();

        await _useCase.ExecuteAsync(CancellationToken.None);

        _mockRefresher.Verify(x => x.ProcessBatchAsync(
            It.IsAny<IReadOnlyList<Ip>>(), It.IsAny<CancellationToken>()), Times.Never());
    }

    [Fact]
    public async Task ExecuteAsync__SinglePage__PassesThatBatchToRefresher()
    {
        var batch = new List<Ip> { AnIp("1.2.3.4") };
        SetupPages(batch);

        await _useCase.ExecuteAsync(CancellationToken.None);

        _mockRefresher.Verify(x => x.ProcessBatchAsync(batch, It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task ExecuteAsync__MultiplePages__RequestsIncrementingPagesUntilEmpty()
    {
        SetupPages(
            new List<Ip> { AnIp("1.1.1.1") },
            new List<Ip> { AnIp("2.2.2.2") });

        await _useCase.ExecuteAsync(CancellationToken.None);

        _mockDbReader.Verify(x => x.FetchPageAsync(0, ExpectedPageSize, It.IsAny<CancellationToken>()), Times.Once());
        _mockDbReader.Verify(x => x.FetchPageAsync(1, ExpectedPageSize, It.IsAny<CancellationToken>()), Times.Once());
        _mockDbReader.Verify(x => x.FetchPageAsync(2, ExpectedPageSize, It.IsAny<CancellationToken>()), Times.Once());
        _mockDbReader.Verify(x => x.FetchPageAsync(3, It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never());
    }

    [Fact]
    public async Task ExecuteAsync__RefresherThrowsOnFirstBatch__StillProcessesRemainingBatches()
    {
        var failing = new List<Ip> { AnIp("1.1.1.1") };
        var succeeding = new List<Ip> { AnIp("2.2.2.2") };
        SetupPages(failing, succeeding);

        _mockRefresher.Setup(x => x.ProcessBatchAsync(failing, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("ip2c unreachable"));
        _mockRefresher.Setup(x => x.ProcessBatchAsync(succeeding, It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        await _useCase.ExecuteAsync(CancellationToken.None);

        _mockRefresher.Verify(x => x.ProcessBatchAsync(succeeding, It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task ExecuteAsync__WhenCalled__ForwardsCancellationTokenToCollaborators()
    {
        using var cts = new CancellationTokenSource();
        var batch = new List<Ip> { AnIp("1.2.3.4") };
        SetupPages(batch);

        await _useCase.ExecuteAsync(cts.Token);

        _mockDbReader.Verify(x => x.FetchPageAsync(It.IsAny<int>(), It.IsAny<int>(), cts.Token), Times.AtLeastOnce());
        _mockRefresher.Verify(x => x.ProcessBatchAsync(batch, cts.Token), Times.Once());
    }
}