using CoreTutorial.Entities;

namespace CoreTutorial.InMemGamesRepository;

public class InMemgamesRepository : IGamesRepository
{


    private readonly List<Game> games = new List<Game>
    {
        new Game
        {
            Id = 1,
            Name = "Street Fighter II",
            Genre = "Fighting",
            Price = 59.99m,
            ReleaseDate = new DateTime(2017, 3, 3),
            ImageUri = "https://placehold.co/100",
        },
        new Game
        {
            Id = 2,
            Name = "Final Fantasy",
            Genre = "Role-Playing",
            Price = 19.99m,
            ReleaseDate = new DateTime(2020, 3, 5),
            ImageUri = "https://placehold.co/100",
        },
        new Game
        {
            Id = 3,
            Name = "Oh Romeo",
            Genre = "Role-Playing",
            Price = 109.99m,
            ReleaseDate = new DateTime(2021, 2, 23),
            ImageUri = "https://placehold.co/100",
        }
    };

    public async Task<IEnumerable<Game>> GetAllGamesAsync()
    {
        return games;
    }

    public async Task<Game?> GetGameByIdAsync(int id)
    {
        return games.Find(i => i.Id == id);
    }

    public async Task AddGameAsync(Game game)
    {
        game.Id = games.Max(game => game.Id) + 1;
        games.Add(game);
    }
    public async Task DeleteGameAsync(int id)
    {
        Game? existingGame = await GetGameByIdAsync(id);
        if (existingGame is not null)
        {
            games.Remove(existingGame);
        }
    }

    public async Task UpdateGameAsync(Game updatedGame)
    {
        var index = games.FindIndex(i => i.Id == updatedGame.Id);
        games[index] = updatedGame;
    }

}
