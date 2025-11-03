namespace laba11
{
    public class StopWatchDemo
    {
        public int House { get; private set; }
        public int Minutes { get; private set; }
        public int Seconds { get; private set; }
        public int Millisecunds { get; private set; }
        private readonly int tickStep;
        public StopWatchDemo(int tickStep = 15)
        {
            this.tickStep = tickStep;
        }
        public void Tick()
        {
            Millisecunds += 15;
            if (Millisecunds >= 1000)
            {
                Millisecunds = 0;
                Seconds++;
            }
            if (Seconds >= 60)
            {
                Seconds = 0;
                Minutes++;
            }
            if (Minutes >= 60)
            {
                Minutes = 0;
                House++;
            }
        }
        public void Reset()
        {
            House = Minutes = Seconds = Millisecunds = 0;
        }
        public string GetFormatedTime()
        {
            return $"{House:00}:{Minutes:00}:{Seconds:00}:{Millisecunds:00}";
        }

    }
}
