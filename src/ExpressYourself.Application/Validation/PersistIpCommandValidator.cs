using FluentValidation;

namespace ExpressYourself.Application.Ips;

public sealed class PersistIpCommandValidator : AbstractValidator<PersistIpCommand>
{
    public PersistIpCommandValidator()
    {
        RuleFor(x => x.Address).NotEmpty();

        // if country given, every attribute must be given
        When(x => x.TwoLetterCode is not null, () =>
        {
            RuleFor(x => x.TwoLetterCode!).Length(2).Matches("^[A-Z]{2}$");
            RuleFor(x => x.ThreeLetterCode!).NotEmpty().Length(3).Matches("^[A-Z]{3}$");
            RuleFor(x => x.CountryName!).NotEmpty();
        });
    }
}