using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;

namespace GymManagmentSystem.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer> , ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {
            this._dbContext = dbContext;
        }
    }
}
