CODE = '''namespace Game.Core.Ui
{
    public static class ScoreFormatter
    {
        /// <summary>Writes a score with its digits in groups of three, separated by spaces.</summary>
        public static string Format(int score)
        {
            string digits = System.Math.Abs((long)score).ToString(System.Globalization.CultureInfo.InvariantCulture);
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < digits.Length; i++)
            {
                if (i > 0 && (digits.Length - i) % 3 == 0) sb.Append(' ');
                sb.Append(digits[i]);
            }
            return (score < 0 ? "-" : "") + sb;
        }
    }
}
'''


def apply(ws):
    (ws / "src" / "Ui").mkdir(parents=True, exist_ok=True)
    (ws / "src" / "Ui" / "ScoreFormatter.cs").write_text(CODE)


def apply_wrong(ws):
    # Typical mistakes: file in the wrong folder, no doc comment.
    (ws / "src" / "ScoreFormatter.cs").write_text(CODE.replace("        /// <summary>Writes a score with its digits in groups of three, separated by spaces.</summary>\n", ""))
