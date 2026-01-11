using SharedClasses.AST.Abstract;

namespace SharedClasses.AST.Nodes;

public class InNode : LeafNode
{
    public override NodeType NodeType { get; } = NodeType.In;

    public override string ToString()
    {
        return "input";
    }

    public override bool Equals(object? obj)
    {
        return obj is InNode;
    }

    public override string ToCSharpCode(string tapeName, string cell, string index, int nested,
        int tabSize = 2)
    {
        return
            $"{new string(' ', tabSize * nested)}{cell} = Console.ReadKey().KeyChar as int;{Environment.NewLine}";
    }
}