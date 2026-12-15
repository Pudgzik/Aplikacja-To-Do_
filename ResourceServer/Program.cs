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
        return Results.BadRequest("Nazwa nie moze byc pusta.");

    var zasob = new Zasob { Nazwa = nowy.Nazwa.Trim() };
    db.Zasoby.Add(zasob);
    db.SaveChanges();
    return Results.Ok(zasob);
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