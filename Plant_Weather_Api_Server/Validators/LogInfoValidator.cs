using FluentValidation;
using PlantWeatherApiServer.DTOs.InputDTOs;

namespace PlantWeatherApiServer.Validators;

public class LogInfoValidator : AbstractValidator<LogInfoDto>
{
    public LogInfoValidator()
    {
        RuleFor(x => x.ControllerId)
            .GreaterThan(0)
            .WithMessage("ID контроллера должен быть положительным числом");

        RuleFor(x => x.Status)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("Статус лога обязателен и не должен превышать 50 символов");

        RuleFor(x => x.LogText)
            .NotEmpty()
            .MaximumLength(2000)
            .WithMessage("Текст лога обязателен и не должен превышать 2000 символов");
    }
}