namespace Game.Core
{
    public static class Angles
    {
        // Typical mistake: the range is [-180, 180) instead of (-180, 180].
        public static float Wrap(float degrees)
        {
            double a = degrees % 360.0;
            if (a < -180) a += 360;
            else if (a >= 180) a -= 360;
            return (float)a;
        }
    }
}
