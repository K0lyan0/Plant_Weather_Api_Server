using FluentValidation;
using PlantWeatherApiServer.DTOs.InputDTOs;

namespace PlantWeatherApiServer.Validators;

public class CameraImageValidator : AbstractValidator<CameraImageUploadDto>
{
    public CameraImageValidator()
    {
        RuleFor(x => x.ControllerId)
            .GreaterThan(0)
            .WithMessage("ID контроллера должен быть положительным числом");

        RuleFor(x => x.Image)
            .NotNull()
            .WithMessage("Изображение обязательно");

        RuleFor(x => x.Image)
            .Must(image => image != null && IsValidImageFile(image))
            .WithMessage("Неверный формат файла изображения")
            .When(x => x.Image != null);
    }

    private bool IsValidImageFile(IFormFile file)
    {
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        return allowedExtensions.Contains(extension) && file.Length > 0 && file.Length <= 10 * 1024 * 1024; // 10MB max
    }
}