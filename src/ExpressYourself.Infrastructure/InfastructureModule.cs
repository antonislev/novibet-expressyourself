using Autofac;
using ExpressYourself.Application.Abstractions;
using ExpressYourself.Infrastructure.Caching;
using ExpressYourself.Infrastructure.Persistence.Commands;
using ExpressYourself.Infrastructure.Persistence.Jobs;

public class InfrastructureModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<CountriesCache>()
               .As<ICountriesCache>()
               .SingleInstance();

        builder.RegisterType<IpAddressCache>()
               .As<IIpAddressCache>()
               .SingleInstance();

        builder.RegisterType<DbCountryBatchWriteStore>()
               .As<ICountryBatchWriteStore>()
               .InstancePerLifetimeScope();
        builder.RegisterDecorator<CachedCountryBatchWriteStore, ICountryBatchWriteStore>();

        builder.RegisterType<DbIpBatchUpdate>()
               .As<IIpBatchUpdate>()
               .InstancePerLifetimeScope();
       builder.RegisterDecorator<CachedIpBatchUpdate, IIpBatchUpdate>();
    }
}