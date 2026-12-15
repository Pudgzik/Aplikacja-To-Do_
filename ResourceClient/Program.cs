using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

Console.OutputEncoding = Encoding.UTF8;

var http = new HttpClient { BaseAddress = new Uri("http://localhost:5000") };

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== ZASOBY FIRMY ===");
    Console.WriteLine("1 - Pokaż zasoby");
    Console.WriteLine("2 - Dodaj zasób");
    Console.WriteLine("3 - Wydaj zasób pracownikowi");
    Console.WriteLine("4 - Zwróć zasób");
    Console.WriteLine("5 - Usuń zasób");
    Console.WriteLine("0 - Wyjście");
    Console.Write("Wybór: ");
    var wybor = Console.ReadLine();

    if (wybor == "0") break;

    try
    {
        switch (wybor)
        {
            case "1": await PokazZasoby(); break;
            case "2": await DodajZasob(); break;
            case "3": await WydajZasob(); break;
            case "4": await ZwrocZasob(); break;
            case "5": await UsunZasob(); break;
            default: Console.WriteLine("Nie ma takiej opcji."); break;
        }
    }
    catch (HttpRequestException)
    {
        Console.WriteLine("Brak połączenia z serwerem. Sprawdź, czy serwer jest uruchomiony.");
    }
}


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


async Task DodajZasob()
{
    Console.Write("Nazwa zasobu: ");
    var nazwa = Console.ReadLine() ?? "";

    var odpowiedz = await http.PostAsJsonAsync("/zasoby", new Zasob { Nazwa = nazwa });
    await PokazWynik(odpowiedz, "Dodano zasób.");
}


async Task WydajZasob()
{
    var id = PodajId();
    Console.Write("Imię i nazwisko pracownika: ");
    var pracownik = Console.ReadLine() ?? "";

    var adres = $"/zasoby/{id}/wydaj?pracownik={Uri.EscapeDataString(pracownik)}";
    var odpowiedz = await http.PutAsync(adres, null);
    await PokazWynik(odpowiedz, "Zasób wydany pracownikowi.");
}


async Task ZwrocZasob()
{
    var id = PodajId();
    var odpowiedz = await http.PutAsync($"/zasoby/{id}/zwroc", null);
    await PokazWynik(odpowiedz, "Zasób zwrócony.");
}


async Task UsunZasob()
{
    var id = PodajId();
    var odpowiedz = await http.DeleteAsync($"/zasoby/{id}");
    await PokazWynik(odpowiedz, "Zasób usunięty.");
}


async Task PokazWynik(HttpResponseMessage odpowiedz, string komunikatSukcesu)
{
    if (odpowiedz.IsSuccessStatusCode)
    {
        Console.WriteLine(komunikatSukcesu);
        return;
    }

    var tekst = await odpowiedz.Content.ReadAsStringAsync();
    try { tekst = JsonSerializer.Deserialize<string>(tekst) ?? tekst; } catch { }
    Console.WriteLine("Błąd: " + tekst);
}


static int PodajId()
{
    while (true)
    {
        Console.Write("Podaj id zasobu: ");
        if (int.TryParse(Console.ReadLine(), out int id)) return id;
        Console.WriteLine("To nie jest liczba, spróbuj jeszcze raz.");
    }
}


class Zasob
{
    public int Id { get; set; }
    public string Nazwa { get; set; } = "";
    public string? Pracownik { get; set; }   // null = zasób jest wolny
}