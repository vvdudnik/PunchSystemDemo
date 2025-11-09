using System;

namespace App.Infrastructure.Extension
{
    public static class FloatExtensions
    {
        public static bool IsApproximatelyEqual(this float me, float target)
        {
            return Math.Abs(target - me) <= float.Epsilon;
        }
    }
}