using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<BazaDanych>(opcje => opcje.UseSqlite("Data Source=zasoby.db"));

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BazaDanych>();
    db.Database.EnsureCreated();
}


app.MapGet("/zasoby", (BazaDanych db) => db.Zasoby.ToList());


app.MapPost("/zasoby", (Zasob nowy, BazaDanych db) =>
{
    if (string.IsNullOrWhiteSpace(nowy.Nazwa))
        return Results.BadRequest("Nazwa nie moze byc pusta");

    var zasob = new Zasob { Nazwa = nowy.Nazwa.Trim() };
    db.Zasoby.Add(zasob);
    db.SaveChanges();
    return Results.Ok(zasob);
});


app.MapPut("/zasoby/{id}/wydaj", (int id, string? pracownik, BazaDanych db) =>
{
    if (string.IsNullOrWhiteSpace(pracownik))
        return Results.BadRequest("Podaj imie i nazwisko pracownika)");

    var zasob = db.Zasoby.Find(id);
    if (zasob == null)
        return Results.NotFound("Nie ma zasobu o id " + id + ".");
    if (zasob.Pracownik != null)
        return Results.Conflict("Zasob jest juz wydany pracownikowi " + zasob.Pracownik + ".");

    zasob.Pracownik = pracownik.Trim();
    db.SaveChanges();
    return Results.Ok(zasob);
});


app.MapPut("/zasoby/{id}/zwroc", (int id, BazaDanych db) =>
{
    var zasob = db.Zasoby.Find(id);
    if (zasob == null)
        return Results.NotFound("Nie ma zasobu o id " + id + ".");
    if (zasob.Pracownik == null)
        return Results.Conflict("Ten zasob nie jest wydany");

    zasob.Pracownik = null;
    db.SaveChanges();
    return Results.Ok(zasob);
});

app.MapDelete("/zasoby/{id}", (int id, BazaDanych db) =>
{
    var zasob = db.Zasoby.Find(id);
    if (zasob == null)
        return Results.NotFound("Nie ma zasobu o id " + id + ".");
    if (zasob.Pracownik != null)
        return Results.Conflict("Nie mozna usunac wydanego zasobu. Najpierw go zwroc");

    db.Zasoby.Remove(zasob);
    db.SaveChanges();
    return Results.Ok("Usunięto zasób.");
});

app.Run("http://localhost:5000");


class Zasob
{
    public int Id { get; set; }
    public string Nazwa { get; set; } = "";
    public string? Pracownik { get; set; }   // null = zasob jest wolny
}


class BazaDanych : DbContext
{
    public BazaDanych(DbContextOptions<BazaDanych> opcje) : base(opcje) { }

    public DbSet<Zasob> Zasoby => Set<Zasob>();
}