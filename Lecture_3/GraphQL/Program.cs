using GraphQL.GraphQL.Mutations;
using GraphQL.GraphQL.Queries;
using GraphQL.Services;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
    ConnectionMultiplexer.Connect(
        builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379"));
builder.Services.AddSingleton<DiceService>();

builder.Services
    .AddGraphQLServer()
    .AddQueryType<DiceQueries>()
    .AddMutationType<DiceMutations>();

var app = builder.Build();

app.MapGraphQL();

app.Run();
