namespace CompeTournament.Shared
{
    using System.Collections.Generic;

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new List<T>();

        public int Page { get; set; }

        public int PageSize { get; set; }

        public int Total { get; set; }

        public bool HasMore => Page * PageSize < Total;
    }
}
