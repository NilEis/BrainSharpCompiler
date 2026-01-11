using System.Text;
using SharedClasses.AST.Abstract;

namespace SharedClasses.AST.Nodes;

public class MoveNode : LeafNode
{
    public int Offset { get; init; }
    public override NodeType NodeType { get; } = NodeType.Move;

    public override string ToString()
    {
        return $"move(offset: {Offset})";
    }

    public override bool Equals(object? obj)
    {
        if (obj is MoveNode moveNode)
        {
            return moveNode.Offset == Offset;
        }

        return false;
    }

    public override string ToCSharpCode(string tapeName, string cell, string index, int nested, int tabSize = 2)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"{new string(' ', nested * tabSize)}{index} += {Offset};{Environment.NewLine}");
        sb.AppendLine($"{new string(' ', nested * tabSize)}{cell} = ref {tapeName}[{index}];{Environment.NewLine}");
        return sb.ToString();
    }
}