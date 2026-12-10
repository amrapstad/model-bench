using System;

namespace Game.Core
{
    /// <summary>A save file that can't be read. Line is the 1-based line of the problem, or 0.</summary>
    public sealed class SaveFormatException : Exception
    {
        public SaveFormatException(string message, int line = 0)
            : base(line > 0 ? $"Line {line}: {message}" : message)
        {
            Line = line;
        }

        public int Line { get; }
    }
}
