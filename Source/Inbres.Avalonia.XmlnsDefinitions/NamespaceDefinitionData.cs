namespace Avalonia.Metadata;

public record NamespaceDefinitionData : IEquatable<NamespaceDefinitionData>
{
    public NamespaceDefinitionData(string @namespace)
    {
        Namespace = @namespace;
    }

    public string Namespace { get; }
}