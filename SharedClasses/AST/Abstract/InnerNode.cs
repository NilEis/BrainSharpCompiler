using SharedClasses.AST.Nodes;

namespace SharedClasses.AST.Abstract;

public abstract class InnerNode(Node[] children) : Node
{
    public Node[] Children { get; private set; } = children;

    public void Aggregate()
    {
        var changed = false;
        do
        {
            var res = new List<Node>();
            changed = false;
            for (var i = 0; i < Children.Length; i++)
            {
                var current = Children[i];
                switch (current)
                {
                    case InnerNode innerNode:
                        innerNode.Aggregate();
                        break;
                    case AddNode { Value: 0, Offset: 0 }:
                        continue;
                    case AddNode { Value: 0 } add:
                        current = new MoveNode
                        {
                            Offset = add.Offset
                        };
                        break;
                }

                if (current is MoveNode { Offset: 0 })
                {
                    continue;
                }

                if (i == Children.Length - 1)
                {
                    goto addToChildren;
                }

                var next = Children[i + 1];
                if (current.NodeType != NodeType.Move || next.NodeType != NodeType.Add)
                {
                    goto addToChildren;
                }

                current = new AddNode
                {
                    Offset = (current as MoveNode)!.Offset,
                    Value = (next as AddNode)!.Value
                };
                changed = true;
                i++;
                addToChildren:
                res.Add(current);
            }

            Children = res.ToArray();
        } while (changed);
    }
}