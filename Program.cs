using Restaurant.Data.UnitOfWork;
using Restaurant.Configuration;
using AutoMapper;
using Restaurant.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddDbContext<RestaurantContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("LocalDBConnection")));

// AutoMapper registreren
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddScoped<Restaurant.Data.Repository.IMailRepository, Restaurant.Data.Repository.MailRepository>();

// EmailService blijft hetzelfde
builder.Services.AddScoped<EmailService>();

builder.Services.AddIdentity<CustomUser, IdentityRole>()
.AddEntityFrameworkStores<RestaurantContext>()
.AddDefaultTokenProviders();

builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
{
    options.TokenLifespan = TimeSpan.FromDays(1);
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Gebruiker/Login";
    options.AccessDeniedPath = "/Home/Index";
});

//Winkelmandje
builder.Services.AddDistributedMemoryCache(); // session heeft een cache nodig
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(1); // hoe lang de session bewaard blijft
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true; // verplicht voor GDPR
});


var app = builder.Build();
app.UseSession();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();