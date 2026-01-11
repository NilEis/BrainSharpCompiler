using SharedClasses.AST.Abstract;
using SharedClasses.AST.Nodes;
using Superpower;
using Superpower.Model;
using Superpower.Parsers;

namespace BrainfuckParser;

public static class Parser
{
    public static Result<ProgramNode> ParseProgram(string program)
    {
        program = new string(program.Where(v => ",.[]+-<>".Contains(v)).ToArray());

        TextParser<Node> nodeParser = null!;

        var addParser = Character.EqualTo('+').AtLeastOnce().Select(v => new AddNode { Value = v.Length });
        var subParser = Character.EqualTo('-').AtLeastOnce().Select(v => new AddNode { Value = -v.Length });
        var arithParser = addParser.Or(subParser).AtLeastOnce().Select(Node (v) => new AddNode
        {
            Value = v.Sum(n => n.Value)
        });

        var inParser = Character.EqualTo(',').AtLeastOnce().Select(Node (v) => new InNode());
        var outParser = Character.EqualTo('.').AtLeastOnce().Select(Node (v) => new OutNode());

        var moveRightParser = Character.EqualTo('>').AtLeastOnce().Select(v => new MoveNode { Offset = v.Length });
        var moveLeftParser = Character.EqualTo('<').AtLeastOnce().Select(v => new MoveNode { Offset = -v.Length });
        var moveParser = moveRightParser.Or(moveLeftParser).AtLeastOnce().Select(Node (v) => new MoveNode
        {
            Offset = v.Sum(n => n.Offset)
        });

        var zeroParser = Span.EqualTo("[-]").Value(new ZeroNode() as Node);

        var leafParser = arithParser
            .Or(inParser)
            .Or(outParser)
            .Or(moveParser)
            .Or(zeroParser);


        var loopParser =
            from open in Character.EqualTo('[')
            from body in Parse.Ref(() => nodeParser).Many()
            from close in Character.EqualTo(']')
            select new LoopNode(body.ToArray()) as Node;

        nodeParser = loopParser.Or(leafParser);
        var programParser = Parse.Ref(() => nodeParser).Many().AtEnd().Select(v => new ProgramNode(v.ToArray()));
        return programParser.TryParse(program);
    }
}