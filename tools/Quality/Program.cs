using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

Console.InputEncoding = System.Text.Encoding.UTF8;
var sources = JsonSerializer.Deserialize<Dictionary<string, string>>(Console.In.ReadToEnd())!;
var errors = 0;
foreach (var (path, text) in sources)
{
    var root = CSharpSyntaxTree.ParseText(text.TrimStart('\uFEFF'), path: path).GetRoot();
    foreach (var diagnostic in root.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error))
    {
        Console.Error.WriteLine(diagnostic);
        errors++;
    }

    if (!path.StartsWith("Runner/Assets/Codebase/", StringComparison.Ordinal)) continue;
    void Report(SyntaxNode node, string message, bool error = true)
    {
        var line = node.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
        var label = error ? "error" : "warning";
        Console.Error.WriteLine($"{path}({line}): {label} {message}");
        if (error) errors++;
    }

    void Limit(SyntaxNode node, string name, int count, int warn, int maximum)
    {
        if (count >= warn)
            Report(node, $"{name} has {count} (limit {maximum}). Split responsibilities.", count > maximum);
    }

    foreach (var type in root.DescendantNodes().OfType<TypeDeclarationSyntax>())
        Limit(type, $"{type.Identifier} code lines", Lines(type), 150, 200);

    foreach (var method in root.DescendantNodes().OfType<BaseMethodDeclarationSyntax>())
    {
        Limit(method, "Method code lines", Lines(method), 30, 50);
        if (method is ConstructorDeclarationSyntax ctor)
            Limit(ctor, "Constructor parameters", ctor.ParameterList.Parameters.Count, 4, 6);
    }

    // Check syntax nodes, avoiding matches in strings and comments.
    bool gameplay = path.Contains("/Logic/") || path.Contains("/Data/");
    bool ui = path.EndsWith("/VehicleHud.cs") || path.EndsWith("/LaneButton.cs")
        || path.EndsWith("/LaneButtonFace.cs") || path.Contains("/UI/");
    foreach (var identifier in root.DescendantNodes().OfType<IdentifierNameSyntax>())
    {
        string name = identifier.Identifier.ValueText;
        if (name == "PlayerPrefs" && !path.Contains("/Services/SaveLoad/"))
            Report(identifier, "Access PlayerPrefs only through the save service.");
        if (gameplay && name == "SceneManager")
            Report(identifier, "Move scene changes to infrastructure.");
        if (gameplay && !ui && name == "UI" && identifier.Parent is QualifiedNameSyntax or MemberAccessExpressionSyntax)
            Report(identifier, "Keep UI construction in a view under UI/.");
    }
}

return errors == 0 ? 0 : 1;

static int Lines(SyntaxNode node) => node.DescendantTokens()
    .Select(token => token.GetLocation().GetLineSpan().StartLinePosition.Line)
    .Distinct().Count();
