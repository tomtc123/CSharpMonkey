namespace Monkey;

public class Evaluator
{
    private static readonly IObject NullObj = new Null();
    private static readonly IObject FalseObj = new Boolean() { Value = false };
    private static readonly IObject TrueObj = new Boolean() { Value = true };

    public static IObject Eval(INode node, Environment env)
    {
        switch (node)
        {
            case Ast ast:
                return EvalProgram(ast, env);
            case BlockStatement block:
                return EvalBlockStatement(block, env);
            case ExpressionStatement expr:
                return Eval(expr.Expression, env);
            case IntegerLiteral integerLiteral:
                return new Integer() { Value = integerLiteral.Value };
            case BooleanLiteral booleanLiteral:
                return NativeBoolToBooleanObject(booleanLiteral.Value);
            case PrefixExpression prefix:
                return EvalPrefixExpression(prefix.Operator, Eval(prefix.Right, env));
            case InfixExpression infix:
                return EvalInfixExpression(infix.Operator, Eval(infix.Left, env), Eval(infix.Right, env));
            case IfExpression ifExpr:
                return EvalIfExpression(ifExpr, env);
            case ReturnStatement returnStmt:
                var val = Eval(returnStmt.ReturnValue, env);
                return new ReturnValue() { Value = val };
            case LetStatement letStmt:
                env.Set(letStmt.Name.Value, Eval(letStmt.Value, env));
                break;
            case Identifier ident:
                return EvalIdentifier(ident, env);
        }

        return null;
    }

    private static IObject NativeBoolToBooleanObject(bool input)
    {
        return input ? TrueObj : FalseObj;
    }

    private static IObject EvalProgram(Ast ast, Environment env)
    {
        IObject result = null;
        foreach (var statement in ast.Statements)
        {
            result = Eval(statement, env);
            if (result is ReturnValue ret)
                return ret.Value;
            if (result is Error error)
                return error;
        }

        return result;
    }

    private static IObject EvalBlockStatement(BlockStatement block, Environment env)
    {
        IObject result = null;
        foreach (var statement in block.Statements)
        {
            result = Eval(statement, env);
            if (result != null)
            {
                var rt = result.Type();
                if (rt == ObjectType.ReturnValue || rt == ObjectType.Error)
                    return result; //not result.Value
            }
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
            default:
                return new Error($"$unknown operator {opt} {right.Type()}");
        }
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
            return new Error($"unknown operator -{right.Type()}");
        var value = (right as Integer).Value;
        return new Integer() { Value = -value };
    }

    private static IObject EvalInfixExpression(string opt, IObject left, IObject right)
    {
        if (left is Integer && right is Integer)
            return EvalIntegerInfixExpression(opt, left, right);
        if (opt == "==")
            return NativeBoolToBooleanObject(left == right);
        if (opt == "!=")
            return NativeBoolToBooleanObject(left != right);
        if (left.Type() != right.Type())
            return new Error($"type mismatch {left.Type()} {opt} {right.Type()}");

        return new Error($"unknown operator {left.Type()} {opt} {right.Type()}");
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
            default: return new Error($"unknown operator {left.Type()} {opt} {right.Type()}");
        }
    }

    private static IObject EvalIfExpression(IfExpression ife, Environment env)
    {
        var condition = Eval(ife.Condition, env);
        if (IsTruthy(condition))
        {
            return Eval(ife.Then, env);
        }

        return ife.Else != null ? Eval(ife.Else, env) : NullObj;
    }

    private static bool IsTruthy(IObject obj)
    {
        if (obj == NullObj || obj == FalseObj)
            return false;
        return true;
    }

    private static IObject EvalIdentifier(Identifier node, Environment env)
    {
        var (val, ok) = env.Get(node.Value);
        if (!ok)
        {
            return new Error($"identifier not found {node.Value}");
        }

        return val;
    }
}