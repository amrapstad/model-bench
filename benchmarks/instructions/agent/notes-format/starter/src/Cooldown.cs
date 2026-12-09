namespace Game.Core
{
    public class Cooldown
    {
        readonly double duration;
        double readyAt;

        public Cooldown(double duration)
        {
            this.duration = duration;
        }

        public bool IsReady(double now) => now >= readyAt;

        public void Start(double now)
        {
            readyAt = now + duration;
        }
    }
}
