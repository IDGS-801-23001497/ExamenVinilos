using ApiVinilos;
using ApiVinilos.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. ZONA DE SERVICIOS
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Conexión a SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("cadenaSQL")));

// Habilitar CORS para Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("NuevaPolitica", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

// 2. CONSTRUCCIÓN DE LA APP
var app = builder.Build();

// 3. ZONA DE MIDDLEWARES
app.UseCors("NuevaPolitica");
app.UseHttpsRedirection();
app.MapControllers();

// 4. INYECTAR DATOS DE PRUEBA
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();

    if (!context.Categorias.Any())
    {
        var catVinilos = new Categoria { Nombre = "Discos de Vinilo" };
        var catReproductores = new Categoria { Nombre = "Reproductores" };
        context.Categorias.AddRange(catVinilos, catReproductores);
        context.SaveChanges();

        context.Productos.AddRange(
            // --- REPRODUCTORES (Imágenes seguras de Unsplash) ---
            new Producto { Nombre = "Crosley Cruiser Deluxe", Descripcion = "Tocadiscos retro tipo maletín. Ideal para principiantes que buscan un diseño vintage y portabilidad.", Precio = 1200, ImagenUrl = "https://m.media-amazon.com/images/I/91qLwlo6z-L._AC_UF1000,1000_QL80_.jpg", CategoriaId = catReproductores.Id },
            new Producto { Nombre = "Sony PS-LX310BT", Descripcion = "Diseño moderno y minimalista con conectividad Bluetooth. Sonido de alta fidelidad.", Precio = 4500, ImagenUrl = "https://m.media-amazon.com/images/I/51B0ivsquIL.jpg", CategoriaId = catReproductores.Id },
            new Producto { Nombre = "Tocadiscos Portátil Genérico", Descripcion = "La opción más económica y barata para empezar a escuchar tus discos. Reproductor de 3 velocidades.", Precio = 799, ImagenUrl = "https://m.media-amazon.com/images/I/61p0SINi19L.jpg", CategoriaId = catReproductores.Id },

            // --- VINILOS (Portadas directas) ---
            new Producto { Nombre = "111 - Milo J", Descripcion = "El álbum debut del prodigio argentino que revolucionó la escena. Vinilo de 180 gramos.", Precio = 750, ImagenUrl = "https://i.scdn.co/image/ab67616d0000b27398ee8fad7a30ff328b97d874", CategoriaId = catVinilos.Id },
            new Producto { Nombre = "Yin Yang - Sabino", Descripcion = "Edición especial en vinilo doble del máximo exponente del SabHop.", Precio = 850, ImagenUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRyqCaGRU62yI465gTgHqbiyiohVnMB7QDWybxVYXj23Q&s=10", CategoriaId = catVinilos.Id },
            new Producto { Nombre = "Autopoiética - Mon Laferte", Descripcion = "Una mezcla innovadora de trip-hop, mariachi, cumbia y electrónica.", Precio = 680, ImagenUrl = "https://resources.sanborns.com.mx/imagenes-sanborns-ii/1200/602458691801.jpg", CategoriaId = catVinilos.Id },
            new Producto { Nombre = "Norma - Mon Laferte", Descripcion = "Grabado en una sola toma en los míticos estudios de Capitol Records.", Precio = 650, ImagenUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSyHJZ0b5-MglerIXyoKvvUcMUNHDh7dika-I1QrRl_eA&s=10", CategoriaId = catVinilos.Id },
            new Producto { Nombre = "El Madrileño - C. Tangana", Descripcion = "Una obra maestra que fusiona la tradición española con sonidos urbanos.", Precio = 900, ImagenUrl = "https://i.scdn.co/image/ab67616d0000b273d8ec0490534e13599f4c2a46", CategoriaId = catVinilos.Id },
            new Producto { Nombre = "AM - Arctic Monkeys", Descripcion = "Riffs pesados, ritmos hipnóticos y la voz inconfundible de Alex Turner.", Precio = 600, ImagenUrl = "https://m.media-amazon.com/images/I/71-Y-3usHkL._UF1000,1000_QL80_.jpg", CategoriaId = catVinilos.Id },
            new Producto { Nombre = "Random Access Memories - Daft Punk", Descripcion = "El legendario álbum ganador del Grammy. Una carta de amor a la música electrónica.", Precio = 950, ImagenUrl = "https://m.media-amazon.com/images/I/61Uxg-SWExL._UF1000,1000_QL80_.jpg", CategoriaId = catVinilos.Id }
        );
        context.SaveChanges();
    }
}
app.Run();