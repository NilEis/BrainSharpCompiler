using System.Text;
using SharedClasses.AST.Abstract;

namespace SharedClasses.AST.Nodes;

public class LoopNode(Node[] children) : InnerNode(children)
{
    public override NodeType NodeType { get; } = NodeType.Loop;

    public override string ToString()
    {
        return $"loop({string.Join(' ', Children.Select(v => v.ToString()))})";
    }

    public override bool Equals(object? obj)
    {
        if (obj is LoopNode loopNode && loopNode.Children.Length == Children.Length)
        {
            return !Children.Where((t, i) => !t.Equals(loopNode.Children[i])).Any();
        }

        return false;
    }

    public override string ToCSharpCode(string tapeName, string cell, string index, int nested,
        int tabSize = 2)
    {
        var sb = new StringBuilder();
        sb.Append(' ', nested * tabSize).AppendLine($"while({cell} != 0)");
        sb.Append(' ', nested * tabSize).AppendLine("{");
        foreach (var child in Children)
        {
            sb.Append(child.ToCSharpCode(tapeName, cell, index, nested + 1, tabSize));
        }

        sb.Append(' ', nested * tabSize).AppendLine("}");
        return sb.ToString();
    }
}