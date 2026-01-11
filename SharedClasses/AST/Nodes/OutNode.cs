using SharedClasses.AST.Abstract;

namespace SharedClasses.AST.Nodes;

public class OutNode : LeafNode
{
    public override NodeType NodeType { get; } = NodeType.Out;

    public override string ToString()
    {
        return "output";
    }

    public override bool Equals(object? obj)
    {
        return obj is OutNode;
    }

    public override string ToCSharpCode(string tapeName, string cell, string index, int nested, int tabSize = 2)
    {
        return
            $"{new string(' ', tabSize * nested)}Console.Write((char){cell});{Environment.NewLine}";
    }
}