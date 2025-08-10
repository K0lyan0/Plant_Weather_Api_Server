using FluentValidation;
using PlantWeatherApiServer.DTOs.InputDTOs;

namespace PlantWeatherApiServer.Validators;

public class SensorDataValidator : AbstractValidator<SensorDataDto>
{
    public SensorDataValidator()
    {
        RuleFor(x => x.ControllerId)
            .GreaterThan(0)
            .WithMessage("ID контроллера должен быть положительным числом");

        RuleFor(x => x.Temperature)
            .Must(temp => temp == null || (temp >= -50.0 && temp <= 100.0))
            .WithMessage("Температура должна быть в диапазоне от -50 до 100 градусов или null");

        RuleFor(x => x.HumidityAir)
            .Must(humidity => humidity == null || (humidity >= 0.0 && humidity <= 100.0))
            .WithMessage("Влажность воздуха должна быть в диапазоне от 0 до 100% или null");

        RuleFor(x => x.HumiditySoil)
            .Must(humidity => humidity == null || (humidity >= 0.0 && humidity <= 100.0))
            .WithMessage("Влажность почвы должна быть в диапазоне от 0 до 100% или null");

        RuleFor(x => x.Pressure)
            .Must(pressure => pressure == null || (pressure >= 900.0 && pressure <= 1100.0))
            .WithMessage("Давление должно быть в диапазоне от 900 до 1100 гПа или null");

        RuleFor(x => x.Illuminance)
            .Must(illuminance => illuminance == null || illuminance >= 0.0)
            .WithMessage("Освещенность не может быть отрицательной или null");
    }
}