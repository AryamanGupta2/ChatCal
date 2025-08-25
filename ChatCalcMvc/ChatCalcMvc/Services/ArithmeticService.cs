using System.Globalization;

namespace ChatCalcMvc.Services;

public interface IArithmeticService
{
    double Evaluate(string expression);
}

public class ArithmeticService : IArithmeticService
{
    // Shunting-yard to RPN then evaluate; supports + - * / and parentheses; decimals with '.'
    public double Evaluate(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression)) throw new ArgumentException("Empty expression");

        var output = new Stack<string>();
        var ops = new Stack<char>();

        int i = 0;
        while (i < expression.Length)
        {
            char c = expression[i];
            if (char.IsWhiteSpace(c)) { i++; continue; }

            if (char.IsDigit(c) || (c == '.' && i + 1 < expression.Length && char.IsDigit(expression[i + 1])))
            {
                int start = i;
                i++;
                while (i < expression.Length && (char.IsDigit(expression[i]) || expression[i] == '.')) i++;
                output.Push(expression[start..i]); // number token
                continue;
            }

            if (c == '(') { ops.Push(c); i++; continue; }
            if (c == ')')
            {
                while (ops.Count > 0 && ops.Peek() != '(')
                    PopOp(output, ops.Pop());
                if (ops.Count == 0) throw new ArgumentException("Mismatched parentheses");
                ops.Pop(); // '('
                i++;
                continue;
            }

            if (IsOperator(c))
            {
                while (ops.Count > 0 && IsOperator(ops.Peek()) && Precedence(ops.Peek()) >= Precedence(c))
                    PopOp(output, ops.Pop());
                ops.Push(c);
                i++;
                continue;
            }

            throw new ArgumentException($"Invalid character '{c}'");
        }

        while (ops.Count > 0)
        {
            var op = ops.Pop();
            if (op == '(' || op == ')') throw new ArgumentException("Mismatched parentheses");
            PopOp(output, op);
        }

        // Evaluate RPN (stack contains tokens in reverse; move to list)
        var tokens = output.Reverse().ToList();
        var eval = new Stack<double>();
        foreach (var t in tokens)
        {
            if (IsOperator(t[0]) && t.Length == 1)
            {
                if (eval.Count < 2) throw new ArgumentException("Malformed expression");
                double b = eval.Pop();
                double a = eval.Pop();
                eval.Push(t[0] switch
                {
                    '+' => a + b,
                    '-' => a - b,
                    '*' => a * b,
                    '/' => b == 0 ? throw new DivideByZeroException() : a / b,
                    _ => throw new ArgumentException("Unknown operator")
                });
            }
            else
            {
                if (!double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out var num))
                    throw new ArgumentException($"Invalid number '{t}'");
                eval.Push(num);
            }
        }
        if (eval.Count != 1) throw new ArgumentException("Malformed expression");
        return eval.Pop();
    }

    private static bool IsOperator(char c) => c == '+' || c == '-' || c == '*' || c == '/';
    private static int Precedence(char c) => c == '+' || c == '-' ? 1 : 2;

    private static void PopOp(Stack<string> output, char op)
    {
        output.Push(op.ToString());
    }
}
