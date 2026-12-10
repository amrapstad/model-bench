using System.Collections.Generic;

namespace Game.Core
{
    public enum CommandType
    {
        Unknown,
        Fight,
        Bomb,
        Potion,
        Pick,
        Climb,
        Look,
        Quit,
    }

    /// <summary>A parsed text command. Several words map to each command; case is ignored.</summary>
    public sealed class Command
    {
        private static readonly Dictionary<string, CommandType> Words = new Dictionary<string, CommandType>
        {
            ["fight"] = CommandType.Fight, ["f"] = CommandType.Fight, ["attack"] = CommandType.Fight,
            ["bomb"] = CommandType.Bomb, ["b"] = CommandType.Bomb,
            ["potion"] = CommandType.Potion, ["drink"] = CommandType.Potion, ["p"] = CommandType.Potion,
            ["pick"] = CommandType.Pick, ["take"] = CommandType.Pick, ["t"] = CommandType.Pick,
            ["climb"] = CommandType.Climb, ["up"] = CommandType.Climb, ["c"] = CommandType.Climb,
            ["look"] = CommandType.Look, ["l"] = CommandType.Look,
            ["quit"] = CommandType.Quit, ["q"] = CommandType.Quit,
        };

        public Command(CommandType type, string text)
        {
            Type = type;
            Text = text;
        }

        public CommandType Type { get; }

        /// <summary>The text the command was parsed from.</summary>
        public string Text { get; }

        public static Command Parse(string input)
        {
            string word = (input ?? "").Trim().ToLowerInvariant();
            return new Command(Words.TryGetValue(word, out CommandType type) ? type : CommandType.Unknown, input ?? "");
        }
    }
}
