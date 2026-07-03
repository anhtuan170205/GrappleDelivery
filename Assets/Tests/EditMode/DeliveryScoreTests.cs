using System;
using System.Reflection;
using NUnit.Framework;

namespace GrappleDelivery.Tests
{
    public sealed class DeliveryScoreTests
    {
        [Test]
        public void CleanDeliveryEarnsAllSecondaryObjectives()
        {
            var result = Calculate(true, 18f, 2, 0f, 100f, 35f, 5, 1f);

            Assert.That(Get<bool>(result, "Delivered"), Is.True);
            Assert.That(Get<bool>(result, "QuickDelivery"), Is.True);
            Assert.That(Get<bool>(result, "LowGrapple"), Is.True);
            Assert.That(Get<bool>(result, "CleanPackage"), Is.True);
            Assert.That(Get<int>(result, "Rating"), Is.EqualTo(4));
            Assert.That(Get<int>(result, "Score"), Is.GreaterThan(800));
        }

        [Test]
        public void DamagedSlowDeliveryLosesOptionalObjectives()
        {
            var result = Calculate(true, 52f, 9, 35f, 100f, 35f, 5, 1f);

            Assert.That(Get<bool>(result, "Delivered"), Is.True);
            Assert.That(Get<bool>(result, "QuickDelivery"), Is.False);
            Assert.That(Get<bool>(result, "LowGrapple"), Is.False);
            Assert.That(Get<bool>(result, "CleanPackage"), Is.False);
            Assert.That(Get<int>(result, "Rating"), Is.EqualTo(1));
            Assert.That(Get<float>(result, "DamagePercent"), Is.EqualTo(0.35f).Within(0.001f));
        }

        [Test]
        public void FailedDeliveryCannotEarnChecklistRating()
        {
            var result = Calculate(false, 12f, 1, 100f, 100f, 35f, 5, 1f);

            Assert.That(Get<bool>(result, "Delivered"), Is.False);
            Assert.That(Get<bool>(result, "QuickDelivery"), Is.False);
            Assert.That(Get<bool>(result, "LowGrapple"), Is.False);
            Assert.That(Get<bool>(result, "CleanPackage"), Is.False);
            Assert.That(Get<int>(result, "Rating"), Is.EqualTo(0));
            Assert.That(Get<int>(result, "Score"), Is.EqualTo(0));
        }

        private static object Calculate(
            bool delivered,
            float timeSeconds,
            int grappleCount,
            float damageTaken,
            float maxDurability,
            float quickDeliverySeconds,
            int lowGrappleTarget,
            float cleanDamageLimit)
        {
            var scoreType = Type.GetType("GrappleDelivery.Runtime.DeliveryScore, Assembly-CSharp");
            Assert.That(scoreType, Is.Not.Null, "DeliveryScore type was not found in Assembly-CSharp.");

            var method = scoreType.GetMethod("Calculate", BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null, "DeliveryScore.Calculate was not found.");

            return method.Invoke(
                null,
                new object[]
                {
                    delivered,
                    timeSeconds,
                    grappleCount,
                    damageTaken,
                    maxDurability,
                    quickDeliverySeconds,
                    lowGrappleTarget,
                    cleanDamageLimit
                });
        }

        private static T Get<T>(object result, string propertyName)
        {
            var property = result.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
            Assert.That(property, Is.Not.Null, $"{propertyName} was not found on DeliveryResult.");
            return (T)property.GetValue(result);
        }
    }
}
