using FluentValidation;
using PlantWeatherApiServer.DTOs.InputDTOs;

namespace PlantWeatherApiServer.Validators;

public class ControllerInfoValidator : AbstractValidator<ControllerInfoDto>
{
    public ControllerInfoValidator()
    {
        RuleFor(x => x.Model)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.Model))
            .WithMessage("Модель контроллера не должна превышать 100 символов");

        RuleFor(x => x.IPAddress)
            .MaximumLength(45)
            .When(x => !string.IsNullOrEmpty(x.IPAddress))
            .WithMessage("IP адрес не должен превышать 45 символов");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180.0, 180.0)
            .WithMessage("Долгота должна быть в диапазоне от -180 до 180");

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90.0, 90.0)
            .WithMessage("Широта должна быть в диапазоне от -90 до 90");

        RuleFor(x => x.RegionId)
            .GreaterThan(0)
            .WithMessage("ID региона должен быть положительным числом");
    }
}