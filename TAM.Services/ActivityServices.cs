using TAM.Core;

namespace TAM.Services
{
    public class ActivityService
    {
        private readonly Dictionary<string, Participant> _participants =
            new(StringComparer.OrdinalIgnoreCase);

        private readonly List<string> _events = new();

        public IReadOnlyList<string> Events => _events;

        public int PeakParticipants { get; private set; }

        public int ConnectedCount =>
            _participants.Values.Count(p => p.IsConnected);

        public int DisconnectedCount =>
            _participants.Values.Count(p => !p.IsConnected);

        public void Update(IEnumerable<Participant> currentParticipants)
        {
            var now = DateTime.Now;

            var currentNames = currentParticipants
                .Select(p => p.Name)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var name in currentNames)
            {
                if (!_participants.TryGetValue(name, out var participant))
                {
                    _participants[name] = new Participant
                    {
                        Name = name,
                        IsConnected = true,
                        JoinedAt = now,
                        LastSeen = now
                    };

                    AddEvent($"{name} detected");
                }
                else
                {
                    if (!participant.IsConnected)
                    {
                        participant.IsConnected = true;
                        participant.JoinedAt = now;
                        participant.LeftAt = null;

                        AddEvent($"{name} rejoined");
                    }

                    participant.LastSeen = now;
                }
            }

            foreach (var participant in _participants.Values)
            {
                if (participant.IsConnected &&
                    !currentNames.Contains(participant.Name))
                {
                    participant.IsConnected = false;
                    participant.LeftAt = now;

                    AddEvent($"{participant.Name} no longer detected");
                }
            }

            PeakParticipants = Math.Max(
                PeakParticipants,
                ConnectedCount);
        }

        public List<Participant> GetParticipants()
        {
            return _participants.Values
                .OrderByDescending(p => p.IsConnected)
                .ThenBy(p => p.Name)
                .ToList();
        }

        private void AddEvent(string message)
        {
            _events.Insert(
                0,
                $"[{DateTime.Now:HH:mm:ss}] {message}");

            if (_events.Count > 100)
            {
                _events.RemoveAt(_events.Count - 1);
            }
        }
    }
}