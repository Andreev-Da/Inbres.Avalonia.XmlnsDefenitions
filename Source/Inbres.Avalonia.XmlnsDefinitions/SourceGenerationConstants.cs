namespace Avalonia.Metadata;

public static class SourceGenerationConstants
{
    public const string AttributeName = "XmlnsDefinitions";
    public const string AttributeFullName = $"{AttributeName}Attribute";
    
    public const string XmlnsDefinitionsAttributeFileName = "XmlnsDefinitionsAttribute.g.cs";
    public const string XmlnsDefinitionsAttribute = $$"""
        using System;
        
        namespace Avalonia.Metadata;

        [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
        public sealed class {{AttributeFullName}} : Attribute
        {
            
            public {{AttributeFullName}}(string xmlNamespace, string clrNamespacePattern)
            {
                XmlNamespace = xmlNamespace;
                ClrNamespacePattern = clrNamespacePattern;
            }
            public string XmlNamespace { get; }
            public string ClrNamespacePattern { get; }
        }
        """;
}