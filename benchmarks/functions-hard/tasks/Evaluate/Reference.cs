using System;

namespace Game.Core
{
    public static class Calculator
    {
        public static long Evaluate(string expression)
        {
            if (expression == null) throw new FormatException("empty");
            if (expression.Trim().Length == 0) throw new FormatException("empty");
            var p = new Parser(expression);
            long value = p.Sum();
            if (p.Peek != '\0') throw new FormatException($"unexpected '{p.Peek}'");
            return value;
        }

        class Parser
        {
            public readonly string Text;
            public int Pos;
            public Parser(string text) { Text = text; }
            // The next character that isn't whitespace ('\0' at the end). Skips the whitespace.
            public char Peek
            {
                get
                {
                    while (Pos < Text.Length && char.IsWhiteSpace(Text[Pos])) Pos++;
                    return Pos < Text.Length ? Text[Pos] : '\0';
                }
            }

            public long Sum()
            {
                long v = Product();
                while (Peek == '+' || Peek == '-')
                {
                    char op = Text[Pos++];
                    long r = Product();
                    v = op == '+' ? v + r : v - r;
                }
                return v;
            }

            long Product()
            {
                long v = Unary();
                while (Peek == '*' || Peek == '/')
                {
                    char op = Text[Pos++];
                    long r = Unary();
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
                if (!char.IsDigit(Peek)) throw new FormatException("number expected");
                int start = Pos;
                while (Pos < Text.Length && char.IsDigit(Text[Pos])) Pos++;
                if (start == Pos) throw new FormatException("number expected");
                return long.Parse(Text.Substring(start, Pos - start));
            }
        }
    }
}
