using System.Text.RegularExpressions;

namespace Avalonia.Metadata;

public record XmlnsDefinitionData(
    string XmlNamespace,
    Regex ClrNamespaceRegex
) : IEquatable<XmlnsDefinitionData>
{
    public string XmlNamespace { get; } = XmlNamespace;
    public Regex ClrNamespaceRegex { get; } = ClrNamespaceRegex;
}