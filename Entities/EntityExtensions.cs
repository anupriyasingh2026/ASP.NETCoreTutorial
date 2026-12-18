using CoreTutorial.DTOs;

namespace CoreTutorial.Entities;

public static class EntityExtensions
{
    // enxtension method to convert Game entity to GameDto

    public static GameDto AsDto(this Game game)
    {
        return new GameDto(
            game.Id,
            game.Name,
            game.Genre,
            game.Price,
            game.ReleaseDate,
            game.ImageUri
        );
    }

}
