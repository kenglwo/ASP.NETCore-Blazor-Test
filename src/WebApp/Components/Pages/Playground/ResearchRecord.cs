namespace eShop.WebApp.Components.Pages.Playground;

public sealed record ResearchRecord(int Id, string Title, string Author, string Category, int Year)
{
    public static ResearchRecord[] CreateSample()
    {
        string[] categories = ["Neuroscience", "Brain Health", "Informatics", "Genetics", "Psychology"];
        return Enumerable.Range(1, 1000)
            .Select(i => new ResearchRecord(i, $"Research Paper {i}", $"Author {i % 30 + 1}",
                categories[i % categories.Length], 2000 + i % 27))
            .ToArray();
    }
}
