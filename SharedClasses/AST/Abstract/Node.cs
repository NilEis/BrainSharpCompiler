namespace SharedClasses.AST.Abstract;

public abstract class Node
{
    public abstract NodeType NodeType { get; }
    public abstract string ToCSharpCode(string tapeName, string cell, string index, int nested, int tabSize = 2);
}