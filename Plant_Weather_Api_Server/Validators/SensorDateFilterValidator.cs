using FluentValidation;
using PlantWeatherApiServer.DTOs.InputDTOs;

namespace PlantWeatherApiServer.Validators;

public class SensorDateFilterValidator : AbstractValidator<SensorDataFilterDto>
{
    public SensorDateFilterValidator()
    {
        RuleFor(x => x.ControllerId)
            .GreaterThan(0)
            .WithMessage("ID контроллера должен быть положительным числом");

        RuleFor(x => x.FromDate)
            .LessThan(x => x.ToDate)
            .When(x => x.FromDate != default && x.ToDate != default)
            .WithMessage("Начальная дата должна быть меньше конечной даты");

        RuleFor(x => x.ToDate)
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Конечная дата не может быть в будущем");
    }
}
