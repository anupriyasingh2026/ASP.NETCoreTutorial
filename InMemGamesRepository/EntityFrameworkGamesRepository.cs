using CoreTutorial.Data;
using CoreTutorial.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoreTutorial.InMemGamesRepository
{
    public class EntityFrameworkGamesRepository : IGamesRepository
    {
        private readonly GameStroreContext dbContext;

        public EntityFrameworkGamesRepository(GameStroreContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task AddGameAsync(Game game)
        {
            dbContext.Games.Add(game);
            await dbContext.SaveChangesAsync();// changes are happen in Database, so we need to call SaveChanges() to persist the changes to the database
        }

        public async Task<IEnumerable<Game>> GetAllGamesAsync()
        {
            // return Tasj use async and await to make the method asynchronous and return a Task<IEnumerable<Game>> instead of IEnumerable<Game>
            return await dbContext.Games.AsNoTracking().ToListAsync();
            // entity framework not track changes to this entity, so we can use AsNoTracking() to improve performance
        }

        public async Task<Game?> GetGameByIdAsync(int id)
        {
            return await dbContext.Games.AsNoTracking().FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task UpdateGameAsync(Game updatedGame)
        {
            dbContext.Games.Update(updatedGame);
            await dbContext.SaveChangesAsync();
        }


        public async Task DeleteGameAsync(int id)
        {
            dbContext.Games.Where(g => g.Id == id).ExecuteDelete();
            await dbContext.SaveChangesAsync();
        }
    }
}
