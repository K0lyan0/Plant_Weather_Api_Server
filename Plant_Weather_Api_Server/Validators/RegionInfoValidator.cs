using FluentValidation;
using PlantWeatherApiServer.DTOs.InputDTOs;

namespace PlantWeatherApiServer.Validators;

public class RegionInfoValidator : AbstractValidator<RegionInfoDto>
{
    public RegionInfoValidator()
    {
        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(500)
            .WithMessage("Описание региона обязательно и не должно превышать 500 символов");
    }
}