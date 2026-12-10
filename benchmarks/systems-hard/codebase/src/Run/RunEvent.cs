namespace Game.Core
{
    public enum RunEventKind
    {
        Error,
        Info,
        Fight,
        Kill,
        LevelUp,
        Pickup,
        Heal,
        Climb,
        Won,
        Died,
        Quit,
    }

    /// <summary>One thing that happened in response to a command, with text for the player.</summary>
    public sealed class RunEvent
    {
        public RunEvent(RunEventKind kind, string text)
        {
            Kind = kind;
            Text = text;
        }

        public RunEventKind Kind { get; }
        public string Text { get; }

        public override string ToString()
        {
            return $"[{Kind}] {Text}";
        }
    }
}
