using SharedClasses.AST.Abstract;

namespace SharedClasses.AST.Nodes;

public class ZeroNode : LeafNode
{
    public override NodeType NodeType { get; } = NodeType.Zero;

    public override string ToString()
    {
        return "zero";
    }

    public override bool Equals(object? obj)
    {
        return obj is ZeroNode;
    }

    public override string ToCSharpCode(string tapeName, string cell, string index, int nested, int tabSize = 2)
    {
        return
            $"{new string(' ', tabSize * nested)}{cell} = 0;{Environment.NewLine}";
    }
}