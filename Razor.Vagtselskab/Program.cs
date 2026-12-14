using VagtLib;
using Razor.Vagtselskab.Repositories;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddScoped<IVagtRapportRepo, VagtRapportRepo>();
builder.Services.AddScoped<ITildeleVagtRepo, TildeleVagtRepo>();
builder.Services.AddScoped<IBrugerRepo, BrugerRepo>();
builder.Services.AddScoped<IVagtRepo, VagtRepo>();
builder.Services.AddScoped<IFeedbackRepo, FeedbackRepo>(); // Tilføjet af Sofyane Amrhar: US9
builder.Services.AddScoped<DBConnecter>();
// Tilføjet af Ahmad Jakob Meshal: repos og service til US1, US2, US3 og US8
builder.Services.AddScoped<IVagtopgaveRepo, VagtopgaveRepo>(); // Henter vagtopgaver (US1, US2, US3, US8)
builder.Services.AddScoped<IMedarbejderRepo, MedarbejderRepo>(); // Henter medarbejdere med tildelinger og fravær (US2)
builder.Services.AddScoped<IVagttildelingRepo, VagttildelingRepo>(); // Gemmer og fjerner tildelinger (US2, US3)
builder.Services.AddScoped<IRapportvisningRepo, RapportvisningRepo>(); // Henter en rapport til kunden (US8)
builder.Services.AddScoped<TildelingService>(); // Reglerne for at tildele og fjerne (US2, US3)
builder.Services.AddScoped<BrugerService>(); // Reglerne for at oprette kunder og medarbejdere
builder.Services.AddScoped<IVagtbestillingRepo, VagtbestillingRepo>(); // US21: henter, bekræfter og afviser bestillinger
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
var connectionString = builder.Configuration["DefaultConnection"];

//builder.Services.AddScoped<DBConnecter>(serviceProvider =>
//    new DBConnecter());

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

