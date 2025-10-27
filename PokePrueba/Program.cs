using PokePrueba.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("PokeApi", client =>
{
    client.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
});
builder.Services.AddScoped<PokeApiService>();


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.MapGet("/pokemon/{nombre}", async (string nombre, IHttpClientFactory factory) =>
{
    var client = factory.CreateClient("PokeApi");

    try
    {
        var response = await client.GetAsync($"pokemon/{nombre.ToLower()}");

        if (!response.IsSuccessStatusCode)
            return Results.NotFound($"No se encontró el Pokémon '{nombre}'");

        var pokemon = await response.Content.ReadFromJsonAsync<Pokemon>();

        return Results.Ok(pokemon);
    }
    catch (HttpRequestException ex)
    {
        return Results.Problem($"Error al conectarse a la API: {ex.Message}");
    }
});

app.MapGet("/pokemone/{name}", async (string name) =>
{
    var url = $"https://pokeapi.co/api/v2/pokemon/{name}";

    // Se crea una nueva instancia de HttpClient en cada solicitud
    using var client = new HttpClient();

    var response = await client.GetAsync(url);

    if (!response.IsSuccessStatusCode)
        return Results.Problem("No se pudo obtener el Pokemon desde la API");

    var pokemon = await response.Content.ReadFromJsonAsync<Pokemon>();

    return Results.Ok(pokemon);
});


app.MapGet("/items/{nombre}", async (string nombre, PokeApiService service) =>
{
    try
    {
        var item = await service.GetItemAsync(nombre);
        return item is not null
            ? Results.Ok(item)
            : Results.NotFound($"El ítem '{nombre}' no fue encontrado.");
    }
    catch (HttpRequestException ex)
    {
        return Results.Problem($"Error de conexión con la PokeAPI: {ex.Message}");
    }
});
app.Run();




