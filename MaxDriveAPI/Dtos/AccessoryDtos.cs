using System.ComponentModel.DataAnnotations;

namespace MaxDriveAPI.Dtos;

public record AccessoryDto(int Id, string Name, string? Description, decimal Price, int Stock);

public class AccessoryCreateDto
{
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [StringLength(300)] public string? Description { get; set; }
    [Range(0, 99999)] public decimal Price { get; set; }
    [Range(0, int.MaxValue)] public int Stock { get; set; }
}

public class AccessoryUpdateDto : AccessoryCreateDto { }
