
using CoreTutorial.Data;
using CoreTutorial.Endpoints;
using CoreTutorial.Entities;
using CoreTutorial.InMemGamesRepository;
using Microsoft.EntityFrameworkCore;

// configure bunch of application services and middleware here
var builder = WebApplication.CreateBuilder(args);

/*
//builder.Services.AddScoped<IGamesRepository, InMemgamesRepository>();
builder.Services.AddScoped<IGamesRepository, EntityFrameworkGamesRepository>();

//builder.Services.AddSingleton<IGamesRepository, InMemgamesRepository>();

var connString = builder.Configuration.GetConnectionString("GameStoreContext");
builder.Services.AddSqlServer<GameStroreContext>(connString);
*/
builder.Services.AddRepositories(builder.Configuration);
//to build the application, we need to call the Build method on the builder object. This will create an instance of the WebApplication class, which represents the application and its configuration.
var app = builder.Build();

await app.Services.InitializeDBAsync();

app.MapGamesEndpoints();

// Finally, we need to call the Run method on the app object to start the application and listen for incoming HTTP requests.
app.Run();

// launchSetting has url
// "reqiured" keyword helps avoid default and ? , and tell compiller that the variable must be initialized before use. It is used to indicate that a variable is required and cannot be null or uninitialized.