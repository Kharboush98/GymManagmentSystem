using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer> , ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<bool> TrainerHasSessionsAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Sessions
                .AnyAsync(s => s.TrainerId == id, ct);
        }
    }
}
