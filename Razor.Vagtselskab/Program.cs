using VagtLib.Lib;
using Razor.Vagtselskab.Repositories;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddScoped<IVagtRapportRepo, VagtRapportRepo>();
builder.Services.AddScoped<ITildeleVagtRepo, TildeleVagtRepo>();
builder.Services.AddScoped<IBrugerRepo, BrugerRepo>();
builder.Services.AddScoped<IVagtRepo, VagtRepo>();
builder.Services.AddScoped<DBConnecter>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
var connectionString = builder.Configuration["DefaultConnection"];

builder.Services.AddScoped<DBConnecter>(serviceProvider =>
    new DBConnecter());

builder.Services.AddScoped<VagtRepo>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error");
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }

    app.UseHttpsRedirection();

    app.UseRouting();
    app.UseSession();
    app.UseAuthorization();

    app.MapStaticAssets();
    app.MapRazorPages()
       .WithStaticAssets();

    app.Run();

