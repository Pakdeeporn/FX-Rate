using FX_BusinessLogic;
using FX_Data.Contexts;
using FX_Dtos.Helpers;
using FX_Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Configuration.AddJsonFile("serviceconfigs.json", optional: false, reloadOnChange: true);

builder.Services.Configure<ServiceConfig>(builder.Configuration);

builder.Services.AddDbContext<DBContext>(options => options.UseInMemoryDatabase("InMemoryDbTest"));
builder.Services.AddScoped<ICurrencyRepo, CurrencyRepo>();
builder.Services.AddHttpClient<IFrankfurterService, FrankfurterService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.MapGet("/", () => Results.Redirect("/Master/Currency"));

app.Run();
