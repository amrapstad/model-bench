namespace Game.Core
{
    public class Score
    {
        public int Value { get; private set; }

        public void Add(int points)
        {
            if (points > 0) Value += points;
        }
    }
}
