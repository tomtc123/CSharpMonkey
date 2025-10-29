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
                var retValue = Eval(returnStmt.ReturnValue, env);
                return new ReturnValue() { Value = retValue };
            case LetStatement letStmt:
                env.Set(letStmt.Name.Value, Eval(letStmt.Value, env));
                break;
            case AssignmentExpression assign:
                var assignValue = Eval(assign.Value, env);
                env.Set(assign.Name.Value, assignValue);
                return assignValue;
            case Identifier ident:
                return EvalIdentifier(ident, env);
            case StringLiteral stringLiteral:
                return new String() { Value = stringLiteral.Value };
            case FunctionLiteral func:
                return new Function() { Parameters = func.Parameters, Body = func.Body, Env = env };
            case CallExpression callExpression:
                var fn = Eval(callExpression.Function, env);
                var fnArgs = EvalExpressions(callExpression.Arguments, env);
                return ApplyFunction(fn, fnArgs);
            case ArrayLiteral arrayLiteral:
                var elements = EvalExpressions(arrayLiteral.Elements, env);
                if (elements.Count == 1 && IsError(elements[0]))
                    return elements[0];
                return new Array() { Elements = elements };
            case IndexExpression indexExpression:
                var indexLeft = Eval(indexExpression.Left, env);
                if (IsError(indexLeft))
                    return indexLeft;
                var index = Eval(indexExpression.Index, env);
                if (IsError(index))
                    return index;
                return EvalIndexExpression(indexLeft, index);
            case HashLiteral hashLiteral:
                return EvalHashLiteral(hashLiteral, env);
        }

        return null;
    }

    private static IObject EvalHashLiteral(HashLiteral hashLiteral, Environment env)
    {
        var hash = new Hash();
        var pairs = hash.Pairs;
        foreach (var item in hashLiteral.Pairs)
        {
            var key = Eval(item.Key, env);
            if (IsError(key))
                return key;
            if (key is not IHashable hashable)
                return new Error("unexpected hash key");
            var value = Eval(item.Value, env);
            if (IsError(value))
                return value;
            var hashed = hashable.HashKey();
            pairs[hashed] = new HashPair() { Key = key, Value = value };
        }

        return hash;
    }

    private static IObject EvalIndexExpression(IObject left, IObject index)
    {
        if (left.Type() == ObjectType.Array && index.Type() == ObjectType.Integer)
            return EvalArrayIndexExpression(left, index);
        if (left.Type() == ObjectType.Hash)
            return EvalHashIndexExpression(left, index);
        return new Error("Index expression not supported");
    }

    private static IObject EvalHashIndexExpression(IObject left, IObject index)
    {
        var hashObj = left as Hash;
        if (index is not IHashable hashable)
            return new Error($"unusable as hash key:{index.Type()}");
        if (hashObj != null && hashObj.Pairs.TryGetValue(hashable.HashKey(), out var pair))
        {
            return pair.Value;
        }

        return NullObj;
    }

    private static IObject EvalArrayIndexExpression(IObject array, IObject index)
    {
        if (array is not Array arrayObj)
        {
            return NullObj;
        }

        var idx = ((Integer)index).Value;
        var count = arrayObj.Elements.Count;
        if (idx < 0)
            idx = count + idx;

        if (idx < 0 || idx >= count)
        {
            return NullObj;
        }

        return arrayObj.Elements[(int)idx];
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

    private static bool IsError(IObject obj)
    {
        return obj != null && obj.Type() == ObjectType.Error;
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
        if (left is String && right is String)
            return EvalStringInfixExpression(opt, left, right);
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

    private static IObject EvalStringInfixExpression(string opt, IObject left, IObject right)
    {
        var leftVal = (left as String).Value;
        var rightVal = (right as String).Value;
        if (opt == "+")
        {
            return new String() { Value = leftVal + rightVal };
        }

        return new Error($"unknown operator {opt} {leftVal} {rightVal}");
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
        if (ok)
            return val;
        var (builtin, builtinOk) = Builtins.GetBuiltin(node.Value);
        if (builtinOk)
            return builtin;
        return new Error($"identifier not found {node.Value}");
    }

    private static List<IObject> EvalExpressions(List<IExpression> exps, Environment env)
    {
        var result = new List<IObject>();
        foreach (var exp in exps)
        {
            var evaluated = Eval(exp, env);
            if (IsError(evaluated))
                return new List<IObject> { evaluated };
            result.Add(evaluated); //not Append, List.Append return new sequence in c#
        }

        return result;
    }

    private static Environment ExtendFunctionEnv(Function fn, List<IObject> args)
    {
        var env = Environment.NewEnclosedEnvironment(fn.Env);
        var fnArgs = fn.Parameters;
        for (var i = 0; i < fnArgs.Count; i++)
        {
            env.Set(fnArgs[i].Value, args[i]);
        }

        return env;
    }

    private static IObject UnwrapReturnValue(IObject obj)
    {
        if (obj is ReturnValue ret)
        {
            return ret.Value;
        }

        return obj;
    }

    private static IObject ApplyFunction(IObject fn, List<IObject> args)
    {
        switch (fn)
        {
            case Function function:
            {
                var extendedEnv = ExtendFunctionEnv(function, args);
                var evaluated = Eval(function.Body, extendedEnv);
                return UnwrapReturnValue(evaluated);
            }
            case Builtin builtin:
                return builtin.Fn(args.ToArray());
            default:
                return new Error($"not a function: {fn.Type()}");
        }
    }
}