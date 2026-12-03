using Microsoft.EntityFrameworkCore;
using TaibahWebDev.Data;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext
var connectionString = builder.Configuration.GetConnectionString("WebApplication4Context")
    ?? "Data Source=.\\sqlexpress;Initial Catalog=newdb;Integrated Security=True;Pooling=False;TrustServerCertificate=True";

builder.Services.AddDbContext<TaibahWebDevContext>(options =>
    options.UseSqlServer(connectionString));

// Add MVC Controllers & Views
builder.Services.AddControllersWithViews();

// Lab 6: Add session configuration
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(1);
});

// Lab 7: Swagger & CORS configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(o =>
{
    o.AddPolicy("_myAllowSpecificOrigins", p =>
        p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Enable Swagger in both Development and Deployed environments (Lab 7 & Lab 11)
app.UseSwagger();
app.UseSwaggerUI();

app.UseStaticFiles();

app.UseRouting();

// Lab 7: Enable CORS
app.UseCors("_myAllowSpecificOrigins");

// Lab 6: Enable Session
app.UseSession();

app.UseAuthorization();

// Lab 7: Map API controllers
app.MapControllers();

// Default Route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
