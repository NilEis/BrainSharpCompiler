using System.Text;
using SharedClasses.AST.Abstract;

namespace SharedClasses.AST.Nodes;

public class AddNode : ArithNode
{
    public override NodeType NodeType { get; } = NodeType.Add;

    public override string ToString()
    {
        return $"add(offset: {Offset}, value: {Value})";
    }

    public override bool Equals(object? obj)
    {
        if (obj is AddNode addNode)
        {
            return addNode.Value == Value && addNode.Offset == Offset;
        }

        return false;
    }

    public override string ToCSharpCode(string tapeName, string cell, string index, int nested,
        int tabSize = 2)
    {
        var sb = new StringBuilder();
        if (Offset != 0)
        {
            sb.Append(' ', nested * tabSize).AppendLine($"{index} += {Offset};");
        }

        sb.Append(' ', nested * tabSize).AppendLine($"{cell} += {Value};");
        return sb.ToString();
    }
}