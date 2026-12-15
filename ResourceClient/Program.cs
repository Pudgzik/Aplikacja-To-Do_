using System.Net.Http.Json;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

// Adres serwera
var http = new HttpClient { BaseAddress = new Uri("http://localhost:5000") };

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== ZASOBY FIRMY ===");
    Console.WriteLine("1 - Pokaż zasoby");
    Console.WriteLine("2 - Dodaj zasób");
    Console.WriteLine("0 - Wyjście");
    Console.Write("Wybór: ");
    var wybor = Console.ReadLine();

    if (wybor == "0") break;

    switch (wybor)
    {
        case "1": await PokazZasoby(); break;
        case "2": await DodajZasob(); break;
        default: Console.WriteLine("Nie ma takiej opcji."); break;
    }
}

// Pobiera listę zasobów z serwera i wyświetla ją
async Task PokazZasoby()
{
    var zasoby = await http.GetFromJsonAsync<List<Zasob>>("/zasoby") ?? new List<Zasob>();

    if (zasoby.Count == 0)
    {
        Console.WriteLine("Brak zasobów.");
        return;
    }

    foreach (var z in zasoby)
    {
        var stan = z.Pracownik == null ? "wolny" : "wydany: " + z.Pracownik;
        Console.WriteLine($"[{z.Id}] {z.Nazwa} – {stan}");
    }
}

// Wysyła nowy zasób na serwer
async Task DodajZasob()
{
    Console.Write("Nazwa zasobu: ");
    var nazwa = Console.ReadLine() ?? "";

    var odpowiedz = await http.PostAsJsonAsync("/zasoby", new Zasob { Nazwa = nazwa });
    Console.WriteLine(odpowiedz.IsSuccessStatusCode ? "Dodano zasób." : "Błąd przy dodawaniu.");
}

// Model – taki sam jak na serwerze
class Zasob
{
    public int Id { get; set; }
    public string Nazwa { get; set; } = "";
    public string? Pracownik { get; set; }   // null = zasób jest wolny
}