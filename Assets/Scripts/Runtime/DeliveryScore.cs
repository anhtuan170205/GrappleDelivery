using UnityEngine;

namespace GrappleDelivery.Runtime
{
    public readonly struct DeliveryResult
    {
        public DeliveryResult(
            bool delivered,
            float timeSeconds,
            int grappleCount,
            float damageTaken,
            float damagePercent,
            bool quickDelivery,
            bool lowGrapple,
            bool cleanPackage,
            int rating,
            int score)
        {
            Delivered = delivered;
            TimeSeconds = timeSeconds;
            GrappleCount = grappleCount;
            DamageTaken = damageTaken;
            DamagePercent = damagePercent;
            QuickDelivery = quickDelivery;
            LowGrapple = lowGrapple;
            CleanPackage = cleanPackage;
            Rating = rating;
            Score = score;
        }

        public bool Delivered { get; }
        public float TimeSeconds { get; }
        public int GrappleCount { get; }
        public float DamageTaken { get; }
        public float DamagePercent { get; }
        public bool QuickDelivery { get; }
        public bool LowGrapple { get; }
        public bool CleanPackage { get; }
        public int Rating { get; }
        public int Score { get; }

        public string Title => Delivered ? "Delivered" : "Failed";
    }

    public static class DeliveryScore
    {
        public static DeliveryResult Calculate(
            bool delivered,
            float timeSeconds,
            int grappleCount,
            float damageTaken,
            float maxDurability,
            float quickDeliverySeconds,
            int lowGrappleTarget,
            float cleanDamageLimit)
        {
            timeSeconds = Mathf.Max(0f, timeSeconds);
            grappleCount = Mathf.Max(0, grappleCount);
            damageTaken = Mathf.Max(0f, damageTaken);
            maxDurability = Mathf.Max(1f, maxDurability);
            quickDeliverySeconds = Mathf.Max(1f, quickDeliverySeconds);
            lowGrappleTarget = Mathf.Max(0, lowGrappleTarget);
            cleanDamageLimit = Mathf.Max(0f, cleanDamageLimit);

            var damagePercent = Mathf.Clamp01(damageTaken / maxDurability);
            var quickDelivery = delivered && timeSeconds <= quickDeliverySeconds;
            var lowGrapple = delivered && grappleCount <= lowGrappleTarget;
            var cleanPackage = delivered && damageTaken <= cleanDamageLimit;

            var rating = delivered ? 1 : 0;
            if (quickDelivery)
            {
                rating++;
            }

            if (lowGrapple)
            {
                rating++;
            }

            if (cleanPackage)
            {
                rating++;
            }

            var score = delivered ? 500 : 0;
            score += quickDelivery ? 150 : 0;
            score += lowGrapple ? 150 : 0;
            score += cleanPackage ? 200 : 0;
            score -= Mathf.RoundToInt(damagePercent * 250f);
            score -= delivered ? Mathf.RoundToInt(timeSeconds * 2f) : 0;
            score = Mathf.Max(0, score);

            return new DeliveryResult(
                delivered,
                timeSeconds,
                grappleCount,
                damageTaken,
                damagePercent,
                quickDelivery,
                lowGrapple,
                cleanPackage,
                rating,
                score);
        }
    }
}
