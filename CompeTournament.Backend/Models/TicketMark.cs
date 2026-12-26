namespace CompeTournament.Backend.Models
{
    public class TicketMark
    {
        public TicketMark(string text, string tone, string icon)
        {
            Text = text;
            Tone = tone;
            Icon = icon;
        }

        public string Text { get; }

        public string Tone { get; }

        public string Icon { get; }
    }
}
