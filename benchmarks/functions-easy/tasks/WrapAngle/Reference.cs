namespace Game.Core
{
    public static class Angles
    {
        public static float Wrap(float degrees)
        {
            double a = degrees % 360.0;          // (-360, 360)
            if (a <= -180) a += 360;
            else if (a > 180) a -= 360;
            return (float)a;
        }
    }
}
