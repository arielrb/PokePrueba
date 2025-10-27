using System.Text.Json;

public class PokeApiService
{
    private readonly HttpClient _httpClient;

    public PokeApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("PokeApi");
    }

    public async Task<PokeItem?> GetItemAsync(string nombre)
    {
        var response = await _httpClient.GetAsync($"item/{nombre.ToLower()}");

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();

        // Deserializamos solo lo que necesitamos
        var data = JsonSerializer.Deserialize<PokeItemResponse>(json);

        if (data == null) return null;

        return new PokeItem
        {
            Nombre = data.name,
            Costo = data.cost,
            Categoría = data.category.name,
            Efecto = data.effect_entries.FirstOrDefault()?.effect,
            Sprite = data.sprites.defaultSprite
        };
    }
}
