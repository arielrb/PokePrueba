public class PokeItem
{
    public string Nombre { get; set; } = "";
    public int Costo { get; set; }
    public string Categoría { get; set; } = "";
    public string? Efecto { get; set; }
    public string Sprite { get; set; } = "";
}

// Modelo para la respuesta JSON parcial de la PokeAPI
public class PokeItemResponse
{
    public string name { get; set; } = "";
    public int cost { get; set; }
    public Category category { get; set; } = new();
    public List<EffectEntry> effect_entries { get; set; } = new();
    public Sprites sprites { get; set; } = new();
}

public class Category
{
    public string name { get; set; } = "";
}

public class EffectEntry
{
    public string effect { get; set; } = "";
}

public class Sprites
{
    public string defaultSprite { get; set; } = "";
}
