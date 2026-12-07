namespace KnowledgeNetwork.Graph.Model;

public sealed record Origin(string Source, string Issue, string Field)
{
    public static Origin FromGitHub(string issue, string field) => new("github", issue, field);
}
