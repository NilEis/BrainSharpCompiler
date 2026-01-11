using System.Text;
using SharedClasses.AST.Abstract;

namespace SharedClasses.AST.Nodes;

public class ProgramNode(Node[] children) : InnerNode(children)
{
    public override NodeType NodeType { get; } = NodeType.Program;

    public override string ToString()
    {
        return $"program({string.Join(' ', Children.Select(v => v.ToString()))})";
    }

    public override bool Equals(object? obj)
    {
        if (obj is ProgramNode loopNode && loopNode.Children.Length == Children.Length)
        {
            return !Children.Where((t, i) => !t.Equals(loopNode.Children[i])).Any();
        }

        return false;
    }

    public override string ToCSharpCode(string tapeName, string cell, string index, int nested, int tabSize = 2)
    {
        var sb = new StringBuilder();
        sb.Append(' ', nested * tabSize).AppendLine("{");
        foreach (var child in Children)
        {
            sb.Append(child.ToCSharpCode(tapeName, cell, index, nested + 1, tabSize));
        }

        sb.Append(' ', nested * tabSize).AppendLine("}");
        return sb.ToString();
    }

    public string TranspileProgram(string name, int tabSize = 2)
    {
        var sb = new StringBuilder();
        sb.AppendLine("using System;");
        sb.AppendLine($"public static class {name}");
        sb.AppendLine("{");
        sb.Append(new string(' ', tabSize)).AppendLine("public static void Main(string[] args)");
        sb.Append(new string(' ', tabSize)).AppendLine("{");
        sb.Append(new string(' ', tabSize * 2)).AppendLine("Span<int> tape = stackalloc int[64000];");
        sb.Append(new string(' ', tabSize * 2)).AppendLine("var i = 0;");
        sb.Append(new string(' ', tabSize * 2)).AppendLine("ref int cell = ref tape[0];");
        sb.Append(ToCSharpCode("tape", "cell", "i", 2, tabSize));
        sb.Append(new string(' ', tabSize)).AppendLine("}");
        sb.AppendLine("}");
        return sb.ToString();
    }
}