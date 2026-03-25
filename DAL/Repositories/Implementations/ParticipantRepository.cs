using DAL.Models;
using DAL.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace DAL.Repositories.Implementations;

public class ParticipantRepository(DbContext dbContext, ILogger<Repository<EventParticipant>> logger)
        :Repository<EventParticipant>(dbContext,logger), IParticipantRepository
{
    
}