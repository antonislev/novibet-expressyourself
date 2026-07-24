using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using MediatR;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;


namespace ExpressYourself.Application.Queries;

public sealed class LookupIpQueryHandler : IRequestHandler<LookupIpQuery, IpInfoDto>
{
    private readonly IIpSource _ip2cClient;
    private readonly IIpAddressReader _ipReader;
    private readonly IIpAdressPersistence _persistence;
    private readonly ICountryFinder _countryFinder;
    private readonly ICountryAddStore _countryAddStore;


    public LookupIpQueryHandler(
        IIpSource ip2cClient,
        IIpAdressPersistence persistence,
        IIpAddressReader ipReader,
        ICountryFinder countryFinder,
        ICountryAddStore countryAddStore)
    {
        _ip2cClient = ip2cClient;
        _persistence = persistence;
        _ipReader = ipReader;
        _countryFinder = countryFinder;
        _countryAddStore = countryAddStore;
    }

    public async Task<IpInfoDto> Handle(LookupIpQuery query, CancellationToken ct)
    {
        var fromDb = await _ipReader.FindAsync(query.Address, ct);
            if (fromDb is not null)
                return fromDb;

        var resolved = await _ip2cClient.LookupAsync(query.Address, ct);

        if (resolved.TwoLetterCode is null)
            return resolved;

        var countryId = CountryTwoLetterCode.Create(resolved.TwoLetterCode);
        var found = await _countryFinder.FindByCodeAsync(countryId , ct);

        if (found is null){
            var newCountry = Country.CreateNewCountry(resolved.TwoLetterCode , resolved.ThreeLetterCode! , resolved.CountryName!);
            await _countryAddStore.AddAsync(newCountry , ct);
        }

        var newIP = Ip.CreateNewIp(resolved.Address , countryId);
        await _persistence.Persist(newIP , ct);
        return resolved;
    }
}