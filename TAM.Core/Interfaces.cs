using System.Collections.Generic;

namespace TAM.Core
{
    public interface ITeamsService
    {
        IEnumerable<Participant> GetParticipants();
    }
}