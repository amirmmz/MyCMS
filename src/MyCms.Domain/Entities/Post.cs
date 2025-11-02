namespace MyCms.Domain.Entities;

public class Post
{
    public Guid Id { get; set; }
    public string Type { get; set; } = "post"; // post | page
    public string Title { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public string Content { get; set; } = "";
    public bool Published { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }
}
