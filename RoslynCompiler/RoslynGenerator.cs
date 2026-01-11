using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SharedClasses.AST.Nodes;

namespace RoslynCompiler;

public static class RoslynGenerator
{
    public static Assembly GenerateAssembly(ProgramNode node)
    {
        var code = node.TranspileProgram("amogus");
        var tree = CSharpSyntaxTree.ParseText(code);
        var refs = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location))
            .Select(a => MetadataReference.CreateFromFile(a.Location))
            .ToList();

        var compilation = CSharpCompilation.Create(
            assemblyName: "DynamicAssembly",
            syntaxTrees: [tree],
            references: refs,
            options: new CSharpCompilationOptions(OutputKind.ConsoleApplication)
                .WithOverflowChecks(false)
                .WithOptimizationLevel(OptimizationLevel.Release)
                .WithAllowUnsafe(true)
        );
        using var ms = new MemoryStream();
        var emitResult = compilation.Emit(ms);
        if (!emitResult.Success)
        {
            foreach (var diag in emitResult.Diagnostics)
                Console.WriteLine(diag.ToString());
            throw new Exception("Compilation failed");
        }

        ms.Seek(0, SeekOrigin.Begin);
        var assembly = Assembly.Load(ms.ToArray());
        return assembly;
    }
}