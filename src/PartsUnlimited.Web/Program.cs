using PartsUnlimited.Web;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => $"{HomePage.Title}: {HomePage.GetWelcomeMessage("Guest")}");

app.Run();
