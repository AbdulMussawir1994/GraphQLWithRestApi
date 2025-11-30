using GraphAndRestApi.DataDbContext;
using GraphAndRestApi.GraphQuery;
using GraphAndRestApi.Repositories;
using Microsoft.EntityFrameworkCore;
using static GraphAndRestApi.GraphQuery.Mutation;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

builder.Services.AddDbContextPool<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.CommandTimeout((int)TimeSpan.FromMinutes(1).TotalSeconds)
    )
    .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
);

// Repository
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//// HotChocolate GraphQL server
//builder.Services
//.AddGraphQLServer()
//.AddQueryType<Query>()
//.AddMutationType<Mutation>()
//.AddProjections()
//.AddFiltering()
//.AddSorting();

// HotChocolate GraphQL server
builder.Services
    .AddGraphQLServer()
    .AddQueryType<RootQuery>()
    .AddTypeExtension<BookQuery>()
    .AddTypeExtension<AuthorQuery>()
    .AddTypeExtension<CategoryQuery>()
    .AddMutationType<RootMutation>()
    .AddTypeExtension<BookMutation>()
    .AddTypeExtension<AuthorMutation>()
    .AddTypeExtension<CategoryMutation>()
    .AddProjections()
    .AddFiltering()
    .AddSorting();


var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseAuthorization();

app.MapControllers();
// GraphQL endpoint at /graphql (plays nicely with Banana Cake Pop or GraphiQL)
app.MapGraphQL("/graphql");

app.Run();