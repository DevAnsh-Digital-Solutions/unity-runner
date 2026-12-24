using System.Collections;
using Game;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    public class FrameTests
    {
        [UnityTest]
        public IEnumerator AddStillWorksAfterAFrame()
        {
            var go = new GameObject("probe");
            yield return null;
            Assert.AreEqual(5, Calc.Add(2, 3));
            Object.Destroy(go);
        }
    }
}
