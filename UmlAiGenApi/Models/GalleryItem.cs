namespace UmlAiGenApi.Models;

public sealed record GalleryItem(int Id, string Title, string ImageUrl)
{
    public override string ToString() => $"{Id}: {Title} ({ImageUrl})";
}
