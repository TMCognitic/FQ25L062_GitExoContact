using FQ25L062_GitExoContact.Domain.Entities;
using FQ25L062_GitExoContact.Domain.Repositories;
using FQ25L062_GitExoContact.Domain.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
//Ajout des services de sessions
builder.Services.AddMemoryCache();
builder.Services.AddSession(o =>
{
    o.Cookie.Name = "FQ25L062_GitExoContact.Session";
    o.Cookie.HttpOnly = true;
});

//Enregistrement des Fake Service
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<IList<Contact>>(sp => new List<Contact>()
{
    new Contact(1, "Doe", "John", "john.doe@test.be", 1),
    new Contact(2, "Doe", "Jane", "jane.doe@test.be", 1),
    new Contact(3, "Smith", "John", "john.smith@test.be", 1)
});

builder.Services.AddSingleton<IList<User>>(sp => new List<User>()
{
    new User(1, "thierry.morre@cognitic.be", "Test1234=")
});

builder.Services.AddScoped<IAuthRepository, AuthService>();
builder.Services.AddScoped<IContactRepository, ContactService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
//Activation de la gestion des sessions
app.UseSession();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
