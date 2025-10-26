namespace Monkey;

public class Evaluator
{
    private static readonly IObject NullObj = new Null();
    private static readonly IObject FalseObj = new Boolean() { Value = false };
    private static readonly IObject TrueObj = new Boolean() { Value = true };

    public static IObject Eval(INode node)
    {
        switch (node)
        {
            case Ast ast:
                return EvalStatements(ast.Statements);
            case ExpressionStatement expr:
                return Eval(expr.Expression);
            case IntegerLiteral integerLiteral:
                return new Integer() { Value = integerLiteral.Value };
            case BooleanLiteral booleanLiteral:
                return NativeBoolToBooleanObject(booleanLiteral.Value);
            case PrefixExpression prefix:
                return EvalPrefixExpression(prefix.Operator, Eval(prefix.Right));
            case InfixExpression infix:
                return EvalInfixExpression(infix.Operator, Eval(infix.Left), Eval(infix.Right));
        }

        return null;
    }

    private static IObject NativeBoolToBooleanObject(bool input)
    {
        return input ? TrueObj : FalseObj;
    }

    private static IObject EvalStatements(IList<IStatement> statements)
    {
        IObject result = null;
        foreach (var statement in statements)
        {
            result = Eval(statement);
        }

        return result;
    }

    private static IObject EvalPrefixExpression(string opt, IObject right)
    {
        switch (opt)
        {
            case "!":
                return EvalBangOperatorExpression(right);
            case "-":
                return EvalMinusPrefixOperatorExpression(right);
        }

        return NullObj;
    }

    private static IObject EvalBangOperatorExpression(IObject right)
    {
        if (right == FalseObj || right == NullObj)
            return TrueObj;
        return FalseObj;
    }

    private static IObject EvalMinusPrefixOperatorExpression(IObject right)
    {
        if (right.Type() != ObjectType.Integer)
            return NullObj;
        var value = (right as Integer).Value;
        return new Integer() { Value = -value };
    }

    private static IObject EvalInfixExpression(string opt, IObject left, IObject right)
    {
        if (left is Integer && right is Integer)
            return EvalIntegerInfixExpression(opt, left, right);
        switch (opt)
        {
            case "==": return NativeBoolToBooleanObject(left == right);
            case "!=": return NativeBoolToBooleanObject(left != right);
        }

        return NullObj;
    }

    private static IObject EvalIntegerInfixExpression(string opt, IObject left, IObject right)
    {
        var leftVal = (left as Integer).Value;
        var rightVal = (right as Integer).Value;
        switch (opt)
        {
            case "+": return new Integer() { Value = leftVal + rightVal };
            case "-": return new Integer() { Value = leftVal - rightVal };
            case "*": return new Integer() { Value = leftVal * rightVal };
            case "/": return new Integer() { Value = leftVal / rightVal };
            case "<": return NativeBoolToBooleanObject(leftVal < rightVal);
            case ">": return NativeBoolToBooleanObject(leftVal > rightVal);
            case "==": return NativeBoolToBooleanObject(leftVal == rightVal);
            case "!=": return NativeBoolToBooleanObject(leftVal != rightVal);
            default: return NullObj;
        }
    }
}