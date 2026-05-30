using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
// Veritabanımızı sisteme tanıyoruz
builder.Services.AddDbContext<DukkanContext>(options =>
    options.UseSqlite("Data Source=pazaryeri.db"));
var app = builder.Build();

// 1. TÜM ÜRÜNLERİ GETİR (GET /urunler) - Hata aldığın yer burasıydı!
app.MapGet("/urunler", (DukkanContext db) => 
{
    return db.Urunler.ToList();
});

// 2. YENİ ÜRÜN EKLE (POST /urunler)
app.MapPost("/urunler", (Urun yeniUrun, DukkanContext db) =>
{
    db.Urunler.Add(yeniUrun);
    db.SaveChanges();
    return Results.Ok($"{yeniUrun.Ad} dükkana eklendi ve taşa kazındı!");
});

// 3. TEK BİR ÜRÜN GETİR (GET /urunler/{id})
app.MapGet("/urunler/{id}", (int id, DukkanContext db) =>
{
    var urun = db.Urunler.Find(id);
    if (urun == null) return Results.NotFound("Ürün bulunamadı!");
    return Results.Ok(urun);
});

// 4. ÜRÜN GÜNCELLE (PUT /urunler/{id})
app.MapPut("/urunler/{id}", (int id, Urun guncelUrun, DukkanContext db) =>
{
    var urun = db.Urunler.Find(id);
    if (urun == null) return Results.NotFound("Güncellenecek ürün bulunamadı!");

    urun.Ad = guncelUrun.Ad;
    urun.Fiyat = guncelUrun.Fiyat;
    urun.Stok = guncelUrun.Stok;

    db.SaveChanges();
    return Results.Ok($"{urun.Id} numaralı ürün başarıyla güncellendi!");
});

// 5. ÜRÜN SİL (DELETE /urunler/{id})
app.MapDelete("/urunler/{id}", (int id, DukkanContext db) =>
{
    var urun = db.Urunler.Find(id);
    if (urun == null) return Results.NotFound("Silinecek ürün zaten yok!");

    db.Urunler.Remove(urun);
    db.SaveChanges();
    return Results.Ok("Ürün veritabanından tamamen silindi!");
});

app.Run();

// 3. Ürün Şablonumuz (Sınıf/Model)
public class Urun
{
    public int Id { get; set; } 
    public string Ad { get; set; } = "";
    public int Fiyat { get; set; }
    public int Stok { get; set; }
}
public class DukkanContext : DbContext
{
    public DukkanContext(DbContextOptions<DukkanContext> options) : base(options) { }

    // Veritabanındaki 'Urunler' tablomuzu temsil eden yapı
    public DbSet<Urun> Urunler => Set<Urun>();
}