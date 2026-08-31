using System.Numerics;
using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.IRepositories;
using Microsoft.Extensions.Logging;

namespace Application.Countries.Commands.DeleteCountry
{
    public class DeleteCountryCommandValidator : AbstractValidator<DeleteCountryCommand>
    {
        private readonly ICountryRepository _countryRepository;
        private readonly ILogger<DeleteCountryCommandValidator> _logger;

        public DeleteCountryCommandValidator(ICountryRepository countryRepository,
                                             ILogger<DeleteCountryCommandValidator> logger)
        {
            _countryRepository = countryRepository;
            _logger = logger;

            RuleFor(c => c.CountryId)

           .NotEmpty().WithMessage("Id Must be passed")
           .CustomAsync(async (name, context, cancellationToken) =>
           {
               if (!await CanDeleteCountry(context.InstanceToValidate))
               {
                   context.AddFailure("Delete Country", "Country is not found or has Groceries or Users!");
               }
           });

        }

        public async Task<bool> CanDeleteCountry(DeleteCountryCommand command)
        {
            var country = await _countryRepository.GetCountryWithGroceriesByCountryIdAsync(command.CountryId);

            if (country is null /*|| country.Groceries.Any() || country.UsersIds.Any()*/ )
                return false;

            return true;
        }
    }
}
