
var builder = WebApplication.CreateBuilder(args);

// add services to the container
builder.Services.AddMassTransitRabbitMq(builder.Configuration, Assembly.GetExecutingAssembly());
var app = builder.Build();

// configure the HTTP request pipeline
app.Run();
