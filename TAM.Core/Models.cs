namespace TAM.Core
{
    public class Participant
    {
        public string Name { get; set; } = string.Empty;

        public bool IsConnected { get; set; } = true;

        public DateTime? JoinedAt { get; set; }

        public DateTime? LeftAt { get; set; }

        public DateTime LastSeen { get; set; } = DateTime.Now;
    }
}