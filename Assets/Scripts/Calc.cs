using System;

namespace Game
{
    /// <summary>Small helpers used to exercise the shared CI.</summary>
    public static class Calc
    {
        public static int Add(int a, int b)
        {
            return a + b;
        }

        public static int Multiply(int a, int b)
        {
            return a * b;
        }

        public static int Subtract(int a, int b)
        {
            return a - b;
        }

        /// <summary>Price after a percentage discount, rounded to whole units.</summary>
        public static int Discounted(int price, int percent)
        {
            if (percent < 0 || percent > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(percent), "must be 0 to 100");
            }
            return (int)Math.Round(price * (100 - percent) / 100.0);
        }
    }
}
