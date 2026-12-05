using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Data.Seed;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Repositories;
using ASPCoreFirstApp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<RentalDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection2")));

builder.Services.AddDbContext<AppIdentityDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("IdentityConnection")));

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppIdentityDbContext>();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequiredLength = 4;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
});

builder.Services.AddRazorPages();

// MongoDB : 1. le client (la connexion au serveur)
builder.Services.AddSingleton<IMongoClient>(sp =>
    new MongoClient(builder.Configuration["MongoDb:ConnectionString"]));

// MongoDB : 2. la collection des avis
builder.Services.AddSingleton(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();
    var database = client.GetDatabase(builder.Configuration["MongoDb:DatabaseName"]);
    return database.GetCollection<Review>("reviews");
});

// Services métier
builder.Services.AddScoped<RentalService>();
builder.Services.AddScoped<ReviewService>();
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IRentalService>(sp => sp.GetRequiredService<RentalService>());
builder.Services.AddScoped<RegistrationService>();

//Repository
//builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IGenericRepository<Genre>>(sp =>
    new GenericRepository<Genre>(sp.GetRequiredService<ApplicationDbContext>()));
builder.Services.AddScoped<IGenericRepository<Rental>>(sp =>
    new GenericRepository<Rental>(sp.GetRequiredService<RentalDbContext>()));
builder.Services.AddScoped<IGenericRepository<Customer>>(sp =>
    new GenericRepository<Customer>(sp.GetRequiredService<RentalDbContext>()));



var app = builder.Build();


await IdentitySeeder.SeedAsync(app.Services, app.Configuration);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

//using (var scope = app.Services.CreateScope())
//{
//var service = (MovieService)scope.ServiceProvider
//.GetRequiredService<IMovieService>();

//var genreId = Guid.Parse("84ca0bcd-082c-49cb-aa77-ea2f1f5f8285");

//service.AfficherSqlRequete4(genreId);
//}

app.MapRazorPages();

app.Run();