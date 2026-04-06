using System.Collections.Generic;

namespace MySimpleBackend.Models;

public record NotionTask
{
    public string Name { get; init; } = string.Empty;
    public Dictionary<string, bool> Checkboxes { get; init; } = new();
}