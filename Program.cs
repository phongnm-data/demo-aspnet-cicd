var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello CI/CD with GitHub Actions on Somee!");

app.Run();