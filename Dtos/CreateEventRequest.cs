using System.ComponentModel.DataAnnotations;

namespace EventManager.Api.Dtos;

/// <summary>
/// DTO для создания нового мероприятия.
/// </summary>
public class CreateEventRequest : IValidatableObject
{
    /// <summary>
    /// Название мероприятия. Обязательное поле.
    /// </summary>
    [Required(ErrorMessage = "Название мероприятия обязательно для заполнения")]
    [MinLength(1, ErrorMessage = "Название мероприятия не может быть пустым")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Описание мероприятия.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Дата и время начала мероприятия.
    /// </summary>
    [Required(ErrorMessage = "Дата начала обязательна")]
    public DateTime StartAt { get; set; }

    /// <summary>
    /// Дата и время окончания мероприятия.
    /// </summary>
    [Required(ErrorMessage = "Дата окончания обязательна")]
    public DateTime EndAt { get; set; }

    /// <summary>
    /// Дополнительная проверка корректности данных.
    /// Дата окончания должна быть позже даты начала.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndAt <= StartAt)
        {
            yield return new ValidationResult(
                "Дата окончания должна быть позже даты начала",
                new[] { nameof(EndAt) });
        }
    }
}