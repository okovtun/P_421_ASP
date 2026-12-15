using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ContosoUnivercity.Data;
using ContosoUniversity.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ContosoUnivercityContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ContosoUnivercityContext") ?? throw new InvalidOperationException("Connection string 'ContosoUnivercityContext' not found.")));

// Add services to the container.
builder.Services.AddControllersWithViews();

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

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

CreateDBifNotExists(app);
app.Run();

static void CreateDBifNotExists(IHost host)
{
	using (IServiceScope scope = host.Services.CreateScope())
	{
		IServiceProvider provider = scope.ServiceProvider;
		try
		{
			ContosoUnivercityContext context = provider.GetRequiredService<ContosoUnivercityContext>();
			DbInitializer.Initialize(context);
		}
		catch (Exception ex)
		{
			ILogger<Program> logger = provider.GetRequiredService<ILogger<Program>>();
			logger.LogError(ex, "DB creation failed");
		}
	}
}