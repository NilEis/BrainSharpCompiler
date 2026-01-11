using LLVMSharp.Interop;
using SharedClasses.AST;
using SharedClasses.AST.Abstract;
using SharedClasses.AST.Nodes;

namespace llvmCompiler;

public static class LlvmGenerator
{
    public static string GenerateProgram(ProgramNode program)
    {
        var context = LLVMContextRef.Create();
        var module = context.CreateModuleWithName("brainfuck_module");
        var builder = context.CreateBuilder();

        var i32 = LLVMTypeRef.Int32;
        var voidType = LLVMTypeRef.Void;
        var tapeType = LLVMTypeRef.CreateArray(i32, 64000);

        var zeroValue = LLVMValueRef.CreateConstInt(i32, 0);

        var getchar = LLVMTypeRef.CreateFunction(i32, Array.Empty<LLVMTypeRef>());
        var putchar = LLVMTypeRef.CreateFunction(i32, [i32]);
        var getcharFunc = module.AddFunction("getchar", getchar);
        var putcharFunc = module.AddFunction("putchar", putchar);

        var mainType = LLVMTypeRef.CreateFunction(voidType, [], false);
        var main = module.AddFunction("main", mainType);
        var entry = main.AppendBasicBlock("entry");
        builder.PositionAtEnd(entry);

        var tapeAllocation = builder.BuildAlloca(tapeType, "type");
        var indexAllocation = builder.BuildAlloca(i32, "index");
        builder.BuildStore(zeroValue, indexAllocation);
        var loopB = 0;
        Walk(program);
        return module.PrintToString();


        void Walk(Node node)
        {
            switch (node.NodeType)
            {
                case NodeType.Add:
                {
                    var n = (node as AddNode)!;
                    var indexV = builder.BuildLoad2(i32, indexAllocation, "load_index");
                    var newIndex = n.Offset < 0
                        ? builder.BuildSub(indexV, LLVMValueRef.CreateConstInt(i32, (ulong)Math.Abs(n.Offset)),
                            $"sub({n.Offset})")
                        : builder.BuildAdd(indexV, LLVMValueRef.CreateConstInt(i32, (ulong)n.Offset),
                            $"add({n.Offset})");
                    builder.BuildStore(newIndex, indexAllocation);
                    var indexPtr = builder.BuildInBoundsGEP2(tapeType, tapeAllocation,
                        [zeroValue, newIndex]);
                    var oldV = builder.BuildLoad2(i32, indexPtr, "load_from_index");
                    var newV = n.Value < 0
                        ? builder.BuildSub(oldV, LLVMValueRef.CreateConstInt(i32, (ulong)Math.Abs(n.Value)),
                            $"sub({n.Value})")
                        : builder.BuildAdd(oldV, LLVMValueRef.CreateConstInt(i32, (ulong)n.Value),
                            $"add({n.Value})");
                    builder.BuildStore(newV, indexPtr);
                }
                    break;
                case NodeType.In:
                {
                    var indexV = builder.BuildLoad2(i32, indexAllocation, "load_index");
                    var indexPtr = builder.BuildInBoundsGEP2(tapeType, tapeAllocation,
                        [zeroValue, indexV]);
                    var ch = builder.BuildCall2(getchar, getcharFunc, []);
                    builder.BuildStore(ch, indexPtr);
                }
                    break;
                case NodeType.Loop:
                {
                    var n = (node as LoopNode)!;
                    var loopCond = main.AppendBasicBlock($"loop_cond_{loopB++}");
                    var loopBody = main.AppendBasicBlock($"loop_body_{loopB++}");
                    var loopEnd = main.AppendBasicBlock($"loop_end_{loopB++}");
                    {
                        builder.BuildBr(loopCond);
                        builder.PositionAtEnd(loopCond);
                        var indexV = builder.BuildLoad2(i32, indexAllocation, "load_index");
                        var indexPtr = builder.BuildInBoundsGEP2(tapeType, tapeAllocation,
                            [zeroValue, indexV]);
                        var tapeV = builder.BuildLoad2(i32, indexPtr, "load_from_index");
                        var cmp = builder.BuildICmp(LLVMIntPredicate.LLVMIntNE, tapeV, zeroValue);
                        builder.BuildCondBr(cmp, loopBody, loopEnd);
                    }
                    builder.PositionAtEnd(loopBody);
                    foreach (var child in n.Children)
                    {
                        Walk(child);
                    }

                    builder.BuildBr(loopCond);
                    builder.PositionAtEnd(loopEnd);
                }
                    break;
                case NodeType.Move:
                {
                    var n = (node as MoveNode)!;
                    var indexV = builder.BuildLoad2(i32, indexAllocation, "load_index");
                    var newIndex = n.Offset < 0
                        ? builder.BuildSub(indexV, LLVMValueRef.CreateConstInt(i32, (ulong)Math.Abs(n.Offset)),
                            $"moveLeft({n.Offset})")
                        : builder.BuildAdd(indexV, LLVMValueRef.CreateConstInt(i32, (ulong)n.Offset),
                            $"moveRight({n.Offset})");
                    builder.BuildStore(newIndex, indexAllocation);
                }
                    break;
                case NodeType.Out:
                {
                    var indexV = builder.BuildLoad2(i32, indexAllocation, "load_index");
                    var indexPtr = builder.BuildInBoundsGEP2(tapeType, tapeAllocation,
                        [zeroValue, indexV]);
                    var tapeV = builder.BuildLoad2(i32, indexPtr, "load_from_index");
                    builder.BuildCall2(putchar, putcharFunc, [tapeV]);
                }
                    break;
                case NodeType.Program:
                {
                    var n = (node as ProgramNode)!;
                    foreach (var child in n.Children)
                    {
                        Walk(child);
                    }

                    builder.BuildRetVoid();
                }
                    break;
                case NodeType.Zero:
                {
                    var indexV = builder.BuildLoad2(i32, indexAllocation, "load_index");
                    var indexPtr = builder.BuildInBoundsGEP2(tapeType, tapeAllocation,
                        [zeroValue, indexV]);
                    builder.BuildStore(zeroValue, indexPtr);
                }
                    break;
            }
        }
    }
}