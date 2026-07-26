using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using System.Collections.Concurrent;

namespace ExpressYourself.Application.Services;

public class IpBatchRefresher : IIpBatchRefresher
{
    private readonly IIpSource _gatewayIp2c;
    private readonly ICountryReadStore _countryReader;
    private readonly ICountryBatchWriteStore _countryWriter;
    private readonly IIpBatchUpdate _updater;
    private HashSet<string>? _knownCodes;

    public IpBatchRefresher(
        IIpSource gatewayIp2c,
        ICountryReadStore countryReader,
        ICountryBatchWriteStore countryWriter,
        IIpBatchUpdate updater)
    {
        _gatewayIp2c = gatewayIp2c;
        _countryReader = countryReader;
        _countryWriter = countryWriter;
        _updater = updater;
    }

    public async Task<int> ProcessBatchAsync(IReadOnlyList<Ip> batch, CancellationToken ct)
    {
        _knownCodes ??= await LoadKnownCodesAsync(ct);

        var clientInfos = await FetchBatchFromClient(batch, ct);

        var newCountries = ExtractNewCountries(clientInfos.Values, _knownCodes);

        if (newCountries.Count > 0)
        {
            UpdateKnownCodes(_knownCodes, newCountries);
            await _countryWriter.CreateBatchAsync(newCountries, ct);
        }

        var changed = ResolveChangedIps(batch, clientInfos);
        if (changed.Count > 0)
            await _updater.UpdateBatch(changed, ct);

        return changed.Count;
    }

    private async Task<HashSet<string>> LoadKnownCodesAsync(CancellationToken ct)
    {
        var countries = await _countryReader.GetAllAsync(ct);
        return countries
            .Select(c => c.TwoLetterCode.ToString())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    private async Task<Dictionary<string, IpInfoDto>> FetchBatchFromClient(IReadOnlyList<Ip> batch, CancellationToken ct)
    {
        var infos = new ConcurrentDictionary<string, IpInfoDto>();
        await Parallel.ForEachAsync(batch,
            new ParallelOptions { MaxDegreeOfParallelism = 8, CancellationToken = ct },
            async (ip, token) =>
            {
                var info = await _gatewayIp2c.LookupAsync(ip.Address, token);
                if (info.TwoLetterCode is not null)
                    infos[ip.Address] = info;
            });

        return infos.ToDictionary();
    }

    public static List<Country> ExtractNewCountries(IEnumerable<IpInfoDto> infos, HashSet<string> knownCodes)
    {
        var newCountries = new List<Country>();
        foreach (var info in infos)
            if (!knownCodes.Contains(info.TwoLetterCode!))
                newCountries.Add(Country.CreateNewCountry(
                    info.TwoLetterCode!, info.ThreeLetterCode!, info.CountryName!));

        return newCountries
            .GroupBy(c => c.TwoLetterCode.ToString())
            .Select(g => g.First())
            .ToList();
    }

    public static void UpdateKnownCodes(HashSet<string> knownCodes, List<Country> newCountries)
    {
        foreach (var c in newCountries)
            knownCodes.Add(c.TwoLetterCode.ToString());
    }

    public static List<Ip> ResolveChangedIps(IReadOnlyList<Ip> batch, Dictionary<string, IpInfoDto> clientInfos)
    {
        var changed = new List<Ip>(batch.Count);
        foreach (var ip in batch)
        {
            if (!clientInfos.TryGetValue(ip.Address, out var info)) continue;

            var current = ip.CountryTwoLetterCode?.ToString();
            if (string.Equals(info.TwoLetterCode, current, StringComparison.OrdinalIgnoreCase))
                continue;

            ip.Update(CountryTwoLetterCode.Create(info.TwoLetterCode!));
            changed.Add(ip);
        }
        return changed;
    }
}