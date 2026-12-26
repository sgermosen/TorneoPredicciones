namespace CompeTournament.Backend.Jobs
{
    using System;

    public class JobEntry
    {
        public JobEntry(string name, Type type, TimeSpan interval)
        {
            Name = name;
            Type = type;
            Interval = interval;
        }

        public string Name { get; }

        public Type Type { get; }

        public TimeSpan Interval { get; }
    }
}
