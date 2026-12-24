using System;
using Game;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class CalcTests
    {
        [Test]
        public void Add()
        {
            Assert.AreEqual(5, Calc.Add(2, 3));
        }

        [Test]
        public void Subtract()
        {
            Assert.AreEqual(3, Calc.Subtract(5, 3));   
        }

        [Test]
        public void Discounted()
        {
            Assert.AreEqual(150, Calc.Discounted(200, 25));
        }

        [Test]
        public void DiscountedRejectsABadPercent()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Calc.Discounted(100, 120));
        }
    }
}
