using CoreTutorial.DTOs;
using CoreTutorial.Entities;
using CoreTutorial.InMemGamesRepository;
namespace CoreTutorial.Endpoints;

public static class GameEndpoints
{

    const string GetGameEndPoint = "GetGame";
    public static RouteGroupBuilder MapGamesEndpoints(this IEndpointRouteBuilder routes)
    { 
        //IGamesRepository repository = new(); // would use dependency injection 


        var group = routes.MapGroup("/games").WithParameterValidation(); // check all validation added to the entity


        // configure the HTTP request pipeline here -- based on the pattern invoke handlers 
        routes.MapGet("/", async (IGamesRepository repository) => (await repository.GetAllGamesAsync()).Select(g => g.AsDto()));

        //app.MapGet("/games/{id}", (int id) => games.Find(i => i.Id == id));
        routes.MapGet("/{id}", async (IGamesRepository repository,int id) =>
        {
            Game? game = await repository.GetGameByIdAsync(id);
            if (game is null)
            {
                return Results.NotFound();
            }
            return Results.Ok(game.AsDto());
        }).WithName(GetGameEndPoint);

        routes.MapPost("/", async (IGamesRepository repository,CreateGameDto gameDto) =>
        {
            Game game = new()
            { Genre = gameDto.Genre, Name = gameDto.Name, Price = gameDto.Price, ReleaseDate = gameDto.ReleaseDate, ImageUri = gameDto.ImageUri };

            await repository.AddGameAsync(game);
            return Results.CreatedAtRoute(GetGameEndPoint, new { id = game.Id }, game);
        });

        routes.MapPut("/{id}", async (IGamesRepository repository, int id ,UpdateGameDto updateDto) =>
        {
            Game? existinggame = await repository.GetGameByIdAsync(id);
            if (updateDto is null)
            {
                return Results.NotFound();
            }
            
            existinggame.Name = updateDto.Name + "_edited";
            existinggame.Genre = updateDto.Genre;
            existinggame.ImageUri = updateDto.ImageUri;
            existinggame.Price = updateDto.Price;
            existinggame.ReleaseDate = updateDto.ReleaseDate;

            await repository.UpdateGameAsync(existinggame);
            return Results.NoContent();
        });

        routes.MapDelete("/{id}", async (IGamesRepository repository,int id) =>
        {
            Game? existinggame = await repository.GetGameByIdAsync(id);
            if (existinggame is null)
            {
                return Results.NotFound();
            }
            repository.DeleteGameAsync(id);
            return Results.NoContent();
            //return Results.CreatedAtRoute(GetGameEndPoint, new { id = game.Id }, game);
        });

        return group;

    }
    
}
