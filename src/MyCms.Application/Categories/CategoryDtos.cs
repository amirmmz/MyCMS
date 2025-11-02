namespace MyCms.Application.Categories;

public record CategoryListItemDto(Guid Id, string Name, string Slug);

public class CategoryUpsertDto
{
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.MaxLength(128)]
    public string Name { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.MaxLength(160)]
    public string Slug { get; set; } = "";
}
