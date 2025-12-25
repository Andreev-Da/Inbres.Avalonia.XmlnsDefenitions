using System.Collections.Immutable;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;

namespace Avalonia.Metadata;

public static partial class SourceGeneratorStage
{

    public static IncrementalValuesProvider<XmlnsDefinitionData> FindDefinitionAttributes(this IncrementalGeneratorInitializationContext context)
    {
        return context.CompilationProvider.SelectMany(SelectXmlnsDefinitionAttributes);
    }

    private static ImmutableArray<XmlnsDefinitionData> SelectXmlnsDefinitionAttributes(Compilation compilation, CancellationToken cancellationToken)
    {
        ImmutableArray<AttributeData> assemblyAttributes = compilation.Assembly.GetAttributes();

        List<XmlnsDefinitionData> targetAttributes = new();
        foreach (AttributeData attributeData in assemblyAttributes.Where(XmlnsDefinitionsAttributeFilter))
        {
            string? xmlNamespace = attributeData.ConstructorArguments[0].Value as string;
            string? clrNamespacePattern = attributeData.ConstructorArguments[1].Value as string;
            
            if (xmlNamespace is { } && clrNamespacePattern is { })
            {
                XmlnsDefinitionData xmlnsDefinition = new(xmlNamespace, new Regex(clrNamespacePattern));
                targetAttributes.Add(xmlnsDefinition);
            }
        }
        
        return [..targetAttributes];
    }

    private static bool XmlnsDefinitionsAttributeFilter(AttributeData attributeData)
    {
        return attributeData?.AttributeClass?.Name == SourceGenerationConstants.AttributeFullName;
    }

    //
    // private static XmlnsDefinitionData? GetXmlnsDefinitionsAttribute(GeneratorSyntaxContext context)
    // {
    //     AttributeSyntax attributeNode = (AttributeSyntax)context.Node;
    //     SymbolInfo symbolInfo = context.SemanticModel.GetSymbolInfo(context.Node);
    //     ISymbol? symbol = symbolInfo.Symbol;
    //
    //     if (symbol is not IMethodSymbol attributeSymbol)
    //         return null;
    //
    //     string? xmlNamespace;
    //     string? clrNamespaceRegex;
    //     
    //         
    //     foreach (var parameter in context.SemanticModel.Compilation.Assembly.GetAttributes())
    //     {
    //         switch (parameter?.ToString())
    //         {
    //             case "xmlNamespace":
    //                 xmlNamespace = parameter.ToString();
    //                 break;
    //             case "clrNamespaceRegex":
    //                 clrNamespaceRegex = parameter.ToString();
    //                 break;
    //         }
    //     }
    //
    //     return null;
    //     // if  (symbol is not INamedTypeSymbol symbolSymbol)
    //     //     return null;
    //
    //     // symbolSymbol.GetAttributes();
    //
    //     // AttributeSyntax? attribute = context.Node as AttributeSyntax;ч
    //     //
    //     // if (attribute?.ArgumentList is not { Arguments.Count: >= 2 })
    //     //     return null;
    //     //
    //     // attribute.ArgumentList.N;
    //     // // return node;
    //     //
    //     // throw new NotImplementedException();
    // }
    //
    // private static bool IsXmlnsDefinitionsAttribute(SyntaxNode syntaxNode)
    // {
    //     if (syntaxNode is not AttributeSyntax attribute)
    //         return false;
    //     
    //     string? identifierName = null;
    //     if (attribute.Name is SimpleNameSyntax simpleName)
    //         identifierName = simpleName.Identifier.Text;
    //     
    //     if (attribute.Name is QualifiedNameSyntax qualifiedName)
    //         identifierName = qualifiedName.Right.Identifier.Text;
    //
    //     return identifierName is SourceGenerationConstants.AttributeName
    //         or  SourceGenerationConstants.AttributeFullName;
    // }
}