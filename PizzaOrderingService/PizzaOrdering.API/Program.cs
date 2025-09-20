

var builder = WebApplication.CreateBuilder(args);
// add services to the container
builder.Services.AddMassTransitRabbitMq(builder.Configuration, null);
builder.Services.AddCarter();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
builder.Services.AddMarten(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("Database");
    ArgumentException.ThrowIfNullOrEmpty(connectionString);
    options.Connection(connectionString);
    options.DatabaseSchemaName = "PizzaOrderingDb";
});

var app = builder.Build();
app.MapCarter();
// configure the HTTP request pipeline

app.Run();
