using System.Text.Json;

namespace KnowledgeNetwork.Graph.Sources.GitHub;

public sealed class BoardReader
{
    // repositoryOwner with both fragments reads a board whether the owner is an organization or a
    // person, without a second query to find out which.
    private const string BoardQuery = """
        query BoardItems($owner: String!, $number: Int!, $after: String) {
          repositoryOwner(login: $owner) {
            ... on Organization {
              projectV2(number: $number) {
                ...ProjectItems
              }
            }
            ... on User {
              projectV2(number: $number) {
                ...ProjectItems
              }
            }
          }
        }

        fragment ProjectItems on ProjectV2 {
          items(first: 100, after: $after, archivedStates: [NOT_ARCHIVED]) {
            pageInfo {
              hasNextPage
              endCursor
            }
            nodes {
              fieldValues(first: 100) {
                nodes {
                  ... on ProjectV2ItemFieldSingleSelectValue {
                    name
                    field {
                      ... on ProjectV2SingleSelectField {
                        name
                      }
                    }
                  }
                }
              }
              content {
                __typename
                ... on Issue {
                  number
                  title
                  url
                  state
                  repository {
                    nameWithOwner
                  }
                  parent {
                    number
                    title
                    url
                    state
                    repository {
                      nameWithOwner
                    }
                  }
                  blockedBy(first: 20) {
                    nodes {
                      number
                      title
                      url
                      state
                      repository {
                        nameWithOwner
                      }
                    }
                  }
                }
              }
            }
          }
        }
        """;

    private readonly IGhCliRunner gh;

    public BoardReader(IGhCliRunner gh)
    {
        this.gh = gh;
    }

    public async Task<IReadOnlyList<BoardItem>> ReadAsync(
        string owner,
        int projectNumber,
        CancellationToken cancellationToken = default)
    {
        var items = new List<BoardItem>();
        string? after = null;

        while (true)
        {
            var arguments = new List<string>
            {
                "api",
                "graphql",
                "-f",
                $"query={BoardQuery}",
                // -f sends a value as a string as written; -F would turn a numeric-looking or
                // @-prefixed value into something else. Only the project number wants -F.
                "-f",
                $"owner={owner}",
                "-F",
                $"number={projectNumber}",
            };

            if (after is not null)
            {
                arguments.Add("-f");
                arguments.Add($"after={after}");
            }

            var json = await gh.RunAsync(arguments, cancellationToken);
            var page = ReadPage(json, owner, projectNumber);
            items.AddRange(page.Items);

            if (!page.HasNextPage)
            {
                return items;
            }

            if (string.IsNullOrWhiteSpace(page.EndCursor))
            {
                throw new GitHubCliException("GitHub returned an incomplete page of the board. Try again.");
            }

            after = page.EndCursor;
        }
    }

    private static BoardPage ReadPage(string json, string owner, int projectNumber)
    {
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(json);
        }
        catch (JsonException)
        {
            throw new GitHubCliException(
                "GitHub's answer could not be read. Run `gh auth login` and try again.",
                json);
        }

        using (document)
        {
            var root = document.RootElement;

            if (root.ValueKind != JsonValueKind.Object
                || !root.TryGetProperty("data", out var data)
                || data.ValueKind != JsonValueKind.Object
                || !data.TryGetProperty("repositoryOwner", out var repositoryOwner)
                || repositoryOwner.ValueKind != JsonValueKind.Object
                || !repositoryOwner.TryGetProperty("projectV2", out var project)
                || project.ValueKind != JsonValueKind.Object
                || !project.TryGetProperty("items", out var connection)
                || connection.ValueKind != JsonValueKind.Object)
            {
                throw new GitHubCliException(
                    $"No project board {projectNumber} is readable for {owner}. Check the Board settings and that your GitHub account can open the board.",
                    json);
            }

            var hasNextPage = false;
            string? endCursor = null;

            if (connection.TryGetProperty("pageInfo", out var pageInfo)
                && pageInfo.ValueKind == JsonValueKind.Object)
            {
                hasNextPage = pageInfo.TryGetProperty("hasNextPage", out var hasNext)
                    && hasNext.ValueKind == JsonValueKind.True;
                endCursor = ReadString(pageInfo, "endCursor");
            }

            return new BoardPage(ReadItems(connection), hasNextPage, endCursor);
        }
    }

    private static IReadOnlyList<BoardItem> ReadItems(JsonElement connection)
    {
        if (!connection.TryGetProperty("nodes", out var nodes) || nodes.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        return nodes.EnumerateArray().Select(ReadItem).ToArray();
    }

    private static BoardItem ReadItem(JsonElement item)
    {
        if (item.ValueKind != JsonValueKind.Object)
        {
            return new BoardItem(null, null);
        }

        var status = ReadStatus(item);

        if (!item.TryGetProperty("content", out var content)
            || content.ValueKind != JsonValueKind.Object
            || !IsIssue(content))
        {
            return new BoardItem(status, null);
        }

        return new BoardItem(status, ReadIssue(content));
    }

    private static bool IsIssue(JsonElement content) =>
        ReadString(content, "__typename") == "Issue";

    private static string? ReadStatus(JsonElement item)
    {
        if (!item.TryGetProperty("fieldValues", out var fieldValues)
            || fieldValues.ValueKind != JsonValueKind.Object
            || !fieldValues.TryGetProperty("nodes", out var nodes)
            || nodes.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        foreach (var value in nodes.EnumerateArray())
        {
            if (value.ValueKind != JsonValueKind.Object
                || !value.TryGetProperty("field", out var field)
                || field.ValueKind != JsonValueKind.Object
                || ReadString(field, "name") != "Status")
            {
                continue;
            }

            return ReadString(value, "name");
        }

        return null;
    }

    private static BoardIssue? ReadIssue(JsonElement issue)
    {
        if (issue.ValueKind != JsonValueKind.Object
            || !issue.TryGetProperty("number", out var number)
            || number.ValueKind != JsonValueKind.Number
            || !number.TryGetInt32(out var issueNumber))
        {
            return null;
        }

        return new BoardIssue(
            issueNumber,
            ReadString(issue, "title") ?? "",
            ReadString(issue, "url") ?? "",
            ReadString(issue, "state") ?? "",
            ReadRepository(issue),
            ReadParent(issue),
            ReadBlockers(issue));
    }

    private static string ReadRepository(JsonElement issue) =>
        issue.TryGetProperty("repository", out var repository)
        && repository.ValueKind == JsonValueKind.Object
            ? ReadString(repository, "nameWithOwner") ?? ""
            : "";

    private static BoardIssue? ReadParent(JsonElement issue) =>
        issue.TryGetProperty("parent", out var parent) && parent.ValueKind == JsonValueKind.Object
            ? ReadIssue(parent)
            : null;

    private static IReadOnlyList<BoardIssue> ReadBlockers(JsonElement issue)
    {
        if (!issue.TryGetProperty("blockedBy", out var blockedBy)
            || blockedBy.ValueKind != JsonValueKind.Object
            || !blockedBy.TryGetProperty("nodes", out var nodes)
            || nodes.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        return nodes.EnumerateArray()
            .Select(ReadIssue)
            .OfType<BoardIssue>()
            .ToArray();
    }

    private static string? ReadString(JsonElement element, string property) =>
        element.ValueKind == JsonValueKind.Object
        && element.TryGetProperty(property, out var value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private sealed record BoardPage(IReadOnlyList<BoardItem> Items, bool HasNextPage, string? EndCursor);
}
