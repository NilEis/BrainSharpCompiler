using BrainfuckParser;
using SharedClasses.AST.Nodes;

namespace UnitTests;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void TestParsing()
    {
        TestProgram("+.-,<+>", new ProgramNode
        (
            [
                new AddNode
                {
                    Value = 1
                },
                new OutNode(),
                new AddNode
                {
                    Value = -1
                },
                new InNode(),
                new MoveNode
                {
                    Offset = -1
                },
                new AddNode
                {
                    Value = 1
                },
                new MoveNode
                {
                    Offset = 1
                }
            ]
        ));
        TestProgram("++-,<<>>>", new ProgramNode
        (
            [
                new AddNode
                {
                    Value = 1
                },
                new InNode(),
                new MoveNode
                {
                    Offset = 1
                }
            ]
        ));
        TestProgram("++--,<<>>>", new ProgramNode
        (
            [
                new AddNode
                {
                    Value = 0
                },
                new InNode(),
                new MoveNode
                {
                    Offset = 1
                }
            ]
        ));
    }

    [Test]
    public void TestParsingAggregate()
    {
        TestProgramAggregate("+.-,<+>", new ProgramNode
        (
            [
                new AddNode
                {
                    Value = 1
                },
                new OutNode(),
                new AddNode
                {
                    Value = -1
                },
                new InNode(),
                new AddNode
                {
                    Offset = -1,
                    Value = 1
                },
                new MoveNode
                {
                    Offset = 1
                }
            ]
        ));
        TestProgramAggregate("++-,<<>>>", new ProgramNode
        (
            [
                new AddNode
                {
                    Value = 1
                },
                new InNode(),
                new MoveNode
                {
                    Offset = 1
                }
            ]
        ));
        TestProgramAggregate("++--,<<>>>", new ProgramNode
        (
            [
                new InNode(),
                new MoveNode
                {
                    Offset = 1
                }
            ]
        ));
        TestProgramAggregate(">++--,<<>>>", new ProgramNode
        (
            [
                new MoveNode
                {
                    Offset = 1
                },
                new InNode(),
                new MoveNode
                {
                    Offset = 1
                }
            ]
        ));
        TestProgramAggregate(">+", new ProgramNode
        (
            [
                new AddNode
                {
                    Offset = 1,
                    Value = 1
                }
            ]
        ));
    }

    private static void TestProgram(string input, ProgramNode exprectedResult)
    {
        var parsedProgram = Parser.ParseProgram(input);
        if (parsedProgram.HasValue)
        {
            Assert.That(parsedProgram.Value, Is.EqualTo(exprectedResult));
        }
    }

    private static void TestProgramAggregate(string input, ProgramNode exprectedResult)
    {
        var parsedProgram = Parser.ParseProgram(input);
        if (parsedProgram.HasValue)
        {
            parsedProgram.Value.Aggregate();
            Assert.That(parsedProgram.Value, Is.EqualTo(exprectedResult));
        }
    }
}