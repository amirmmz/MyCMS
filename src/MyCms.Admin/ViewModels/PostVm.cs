using System.ComponentModel.DataAnnotations;

namespace MyCms.Admin.ViewModels;

public class PostVm
{
    public Guid? Id { get; set; }

    [Required, MaxLength(256)]
    public string Title { get; set; } = default!;

    [Required, MaxLength(128)]
    public string Slug { get; set; } = default!;

    [Required]
    public string Type { get; set; } = "post"; // post | page

    public string Content { get; set; } = "";

    public bool Published { get; set; }
}
