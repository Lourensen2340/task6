namespace task6.Generation
{
    public static class ProbabilisticCounter
    {
        public static int SampleAverage(double average, SplitMix64 rng)
        {
            var clamped = Math.Clamp(average, 0.0, 10.0);
            if (clamped <= 0.0) return 0;
            if (clamped >= 10.0) return 10;

            var whole = (int)Math.Floor(clamped);
            var fraction = clamped - whole;
            var extra = rng.NextDouble() < fraction ? 1 : 0;

            return Math.Clamp(whole + extra, 0, 10);
        }
    }
}
