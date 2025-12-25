using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Avalonia.Metadata;

public static partial class SourceGeneratorStage
{
    public static IncrementalValuesProvider<NamespaceDefinitionData> GetAllNamespaces(this IncrementalGeneratorInitializationContext context)
    {
        return context.SyntaxProvider.CreateSyntaxProvider(
            IsTypeDeclaration, 
            GetNamespaceDefinitionData
        ).Where(x => x is not null)!;
        // return context.CompilationProvider.Select(SelectAllNamespaces);
    }

    private static NamespaceDefinitionData? GetNamespaceDefinitionData(GeneratorSyntaxContext context, CancellationToken cancellationToken)
    {
        TypeDeclarationSyntax declarationSyntax = (TypeDeclarationSyntax)context.Node;
        
        ISymbol? declarationSymbol = context.SemanticModel.GetDeclaredSymbol(declarationSyntax, cancellationToken);
        if (declarationSymbol == null)
            return null;

        INamespaceSymbol @namespace = declarationSymbol.ContainingNamespace;
        return new NamespaceDefinitionData(@namespace.ToDisplayString());
    }

    private static bool IsTypeDeclaration(SyntaxNode node, CancellationToken cancellationToken)
    {
        return node is TypeDeclarationSyntax;
    }
}