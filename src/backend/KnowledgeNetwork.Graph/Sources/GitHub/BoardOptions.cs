namespace KnowledgeNetwork.Graph.Sources.GitHub;

public sealed class BoardOptions
{
    public const string SectionName = "Board";

    public string Owner { get; set; } = "";

    public int ProjectNumber { get; set; }
}
