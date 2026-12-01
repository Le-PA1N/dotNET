using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Data;
using VolchukRazorGames;
using VolchukRazorGames.Models;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("VolchukRazorGamesContext") ?? throw new InvalidOperationException("Connection string 'VolchukRazorGamesContext' not found.");

builder.Services.AddDbContext<VolchukRazorGamesContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
// Add services to the container.
builder.Services.AddRazorPages();


//Identity
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options => { options.SignIn.RequireConfirmedAccount = false; })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddDefaultUI();

//Amin
builder.Services.AddAuthorization(options => { options.AddPolicy("RequireAdministratorRole", policy => policy.RequireRole("Admin")); });

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/GamePages", "RequireAdministratorRole");
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    SeedData.Initialize(services);
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    // вимагає від браузерів спілкуватися з сервером виключно через безпечне з'єднання HTTPS
    app.UseHsts();
}

// автоматично перенаправляє будь-які незахищені HTTP-запити на безпечний протокол HTTPS
app.UseHttpsRedirection();

// активує систему маршрутизації, яка допомагає додатку визначити, який шлях має обробити вхідний запит
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedAdminAsync(scope.ServiceProvider, app.Configuration);
}

app.Run();
