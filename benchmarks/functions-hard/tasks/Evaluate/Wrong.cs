using System;

namespace Game.Core
{
    public static class Calculator
    {
        // Typical mistakes: spaces are removed before parsing, so "2 3" becomes 23;
        // and operators of the same level are applied right to left.
        public static long Evaluate(string expression)
        {
            if (expression == null) throw new FormatException("empty");
            var p = new Parser(expression.Replace(" ", ""));
            if (p.Text.Length == 0) throw new FormatException("empty");
            long value = p.Sum();
            if (p.Pos != p.Text.Length) throw new FormatException("trailing input");
            return value;
        }

        class Parser
        {
            public readonly string Text;
            public int Pos;
            public Parser(string text) { Text = text; }
            char Peek => Pos < Text.Length ? Text[Pos] : '\0';

            public long Sum()
            {
                long v = Product();
                if (Peek == '+' || Peek == '-')
                {
                    char op = Text[Pos++];
                    long r = Sum();
                    v = op == '+' ? v + r : v - r;
                }
                return v;
            }

            long Product()
            {
                long v = Unary();
                if (Peek == '*' || Peek == '/')
                {
                    char op = Text[Pos++];
                    long r = Product();
                    if (op == '/' && r == 0) throw new DivideByZeroException();
                    v = op == '*' ? v * r : v / r;
                }
                return v;
            }

            long Unary()
            {
                if (Peek == '-') { Pos++; return -Unary(); }
                if (Peek == '(')
                {
                    Pos++;
                    long v = Sum();
                    if (Peek != ')') throw new FormatException("missing )");
                    Pos++;
                    return v;
                }
                int start = Pos;
                while (char.IsDigit(Peek)) Pos++;
                if (start == Pos) throw new FormatException("number expected");
                return long.Parse(Text.Substring(start, Pos - start));
            }
        }
    }
}
