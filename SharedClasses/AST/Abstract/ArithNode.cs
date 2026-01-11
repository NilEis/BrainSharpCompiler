namespace SharedClasses.AST.Abstract;

public abstract class ArithNode : LeafNode
{
    public int Value { get; init; }
    public int Offset { get; init; } = 0;
}