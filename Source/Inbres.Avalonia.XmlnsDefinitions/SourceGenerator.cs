using System.Collections.Immutable;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using static Avalonia.Metadata.SourceGenerationConstants;

namespace Avalonia.Metadata;

[Generator]
public class SourceGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(postInitialization =>
        {
            postInitialization.AddSource(
                hintName: XmlnsDefinitionsAttributeFileName, 
                SourceText.From(
                    text: XmlnsDefinitionsAttribute, 
                    Encoding.UTF8
                )
            );
        });

        var namespaces = context.GetAllNamespaces()
            .Collect()
            .Select((values, cancellation) => new HashSet<NamespaceDefinitionData>(values));
        
        var targetAttributes = context.FindDefinitionAttributes()
            .Collect();
        
        var source = targetAttributes.Combine(namespaces);
        context.RegisterSourceOutput(source, Execute);
    }
     
    private void Execute(SourceProductionContext context, (ImmutableArray<XmlnsDefinitionData> Left, HashSet<NamespaceDefinitionData> Right) source)
    {
        StringBuilder sb = new();
        sb.AppendLine($"using Avalonia.Metadata;");

        foreach (var xmlnsDefinitionData in source.Left)
        {
            foreach (var namespaceName in source.Right)
            {
                Match match = xmlnsDefinitionData.ClrNamespaceRegex.Match(namespaceName.Namespace);
                if (!match.Success)
                    continue;
            
                sb.Append("[assembly:XmlnsDefinition(\"");
                sb.Append(xmlnsDefinitionData.XmlNamespace);
                sb.Append("\",\"");
                sb.Append(namespaceName.Namespace);
                sb.Append("\")]");
                sb.AppendLine();
            }
        }

        string result = sb.ToString();
        context.AddSource($"XmlnsDefinitions.c.cs", result);
    }
}