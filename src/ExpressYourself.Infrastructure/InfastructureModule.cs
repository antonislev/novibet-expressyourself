using Autofac;
using ExpressYourself.Application.Abstractions;
using ExpressYourself.Infrastructure.Caching;
using ExpressYourself.Infrastructure.Persistence;
using ExpressYourself.Infrastructure.Persistence.Commands;
using ExpressYourself.Infrastructure.Persistence.Jobs;
using ExpressYourself.Infrastructure.Persistence.Queries;

public class InfrastructureModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<CountriesCache>()
               .As<ICountriesCache>()
               .SingleInstance();

        builder.RegisterType<IpAddressReader>()
               .As<IIpAddressReader>()
               .InstancePerLifetimeScope();
        builder.RegisterDecorator<CachedIpAddressReader, IIpAddressReader>();

        builder.RegisterType<IpAdressPersistence>()
               .As<IIpAdressPersistence>()
               .InstancePerLifetimeScope();
        builder.RegisterDecorator<CachedIpPersistence, IIpAdressPersistence>();

        builder.RegisterType<DbCountryAddStore>()
                .As<ICountryAddStore>()
                .InstancePerLifetimeScope();
        builder.RegisterDecorator<CachedCountryAddStore, ICountryAddStore>();

        builder.RegisterType<DbCountryFinder>()
                .As<ICountryFinder>()
                .InstancePerLifetimeScope();
        builder.RegisterDecorator<CachedCountryFinder, ICountryFinder>();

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