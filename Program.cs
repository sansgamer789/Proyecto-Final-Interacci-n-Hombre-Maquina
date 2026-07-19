using MediTwin.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// ==========================
// SERVICIOS
// ==========================

builder.Services.AddControllersWithViews();


// BASE DE DATOS

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));



// SESSION

builder.Services.AddDistributedMemoryCache();


builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);

    options.Cookie.HttpOnly = true;

    options.Cookie.IsEssential = true;
});




var app = builder.Build();




// ==========================
// MIDDLEWARE
// ==========================

app.UseStaticFiles();


app.UseRouting();


app.UseSession();





// ==========================
// RUTA INICIAL CORREGIDA
// ==========================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cuenta}/{action=Login}/{id?}"
);



app.Run();