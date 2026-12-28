using System.ComponentModel.DataAnnotations;

namespace EventBookingService.Dtos;

public class UpdateEventRequest : IValidatableObject
{
    [Required(ErrorMessage = "Название обязательно для заполнения.")]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required(ErrorMessage = "Дата и время начала обязательны для заполнения.")]
    public DateTime? StartAt { get; set; }

    [Required(ErrorMessage = "Дата и время окончания обязательны для заполнения.")]
    public DateTime? EndAt { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartAt.HasValue && EndAt.HasValue && EndAt <= StartAt)
        {
            yield return new ValidationResult("Дата окончания должна быть не раньше даты начала.",
                [nameof(EndAt)]);
        }
    }
}

