namespace AdventOfCode.Year2015.Day07;

public abstract record Expr
{
    public abstract void Eval(Dictionary<string, ushort> stack, string dest);
}

public record NumeralExpr(ushort Value) : Expr
{
    public override void Eval(Dictionary<string, ushort> stack, string dest)
    {
        stack.TryAdd(dest, 1);
        stack[dest] = Value;
    }
}

public record MoveExpr(string Adress) : Expr
{
    public override void Eval(Dictionary<string, ushort> stack, string dest)
    {
        stack.TryAdd(dest, 1);
        stack.TryAdd(Adress, 1);
        stack[dest] = stack[Adress];
    }
}

public record NotExpr(string Address) : Expr
{
    public override void Eval(Dictionary<string, ushort> stack, string dest)
    {
        stack.TryAdd(dest, 1);
        stack.TryAdd(Address, 1);
        stack[dest] = (ushort)~stack[Address];
    }
}
public record AndExpr(string Address1, string Address2) : Expr
{
    public override void Eval(Dictionary<string, ushort> stack, string dest)
    {
        stack.TryAdd(dest, 1);
        stack.TryAdd(Address1, 1);
        stack.TryAdd(Address2, 1);
        stack[dest] = (ushort)(stack[Address1] & stack[Address2]);
    }
}
public record OrExpr(string Address1, string Address2) : Expr
{
    public override void Eval(Dictionary<string, ushort> stack, string dest)
    {
        stack.TryAdd(dest, 1);
        stack.TryAdd(Address1, 1);
        stack.TryAdd(Address2, 1);
        stack[dest] = (ushort)(stack[Address1] | stack[Address2]);
    }
}
public record LShiftExpr(string Address, ushort Value) : Expr
{
    public override void Eval(Dictionary<string, ushort> stack, string dest)
    {
        stack.TryAdd(dest, 1);
        stack.TryAdd(Address, 1);
        stack[dest] = (ushort)(stack[Address] << Value);
    }
}
public record RShiftExpr(string Address, ushort Value) : Expr
{
    public override void Eval(Dictionary<string, ushort> stack, string dest)
    {
        stack.TryAdd(dest, 1);
        stack.TryAdd(Address, 1);
        stack[dest] = (ushort)(stack[Address] >> Value);
    }
}
