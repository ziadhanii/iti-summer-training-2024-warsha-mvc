
namespace Warsha_MVC
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.SignIn.RequireConfirmedAccount = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultUI()
            .AddDefaultTokenProviders();

            builder.Services.AddTransient<IEmailSender, LoggingEmailSender>();
            builder.Services.AddTransient<IEnrollmentService, EnrollmentService>();
            builder.Services.AddTransient<IUserServices, UserServices>();
            // The external providers are registered only when their keys are configured.
            // A scheme with an empty ClientId fails options validation on every request,
            // which would take the whole site down on a fresh clone with no secrets set.
            var authentication = builder.Services.AddAuthentication();

            var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
            var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
            if (!string.IsNullOrEmpty(googleClientId) && !string.IsNullOrEmpty(googleClientSecret))
            {
                authentication.AddGoogle(options =>
                {
                    options.ClientId = googleClientId;
                    options.ClientSecret = googleClientSecret;
                    options.Scope.Add("profile");
                    options.Scope.Add("email");
                });
            }

            var facebookAppId = builder.Configuration["Authentication:Facebook:AppId"];
            var facebookAppSecret = builder.Configuration["Authentication:Facebook:AppSecret"];
            if (!string.IsNullOrEmpty(facebookAppId) && !string.IsNullOrEmpty(facebookAppSecret))
            {
                authentication.AddFacebook(options =>
                {
                    options.AppId = facebookAppId;
                    options.AppSecret = facebookAppSecret;
                });
            }

            var microsoftClientId = builder.Configuration["Authentication:Microsoft:ClientId"];
            var microsoftClientSecret = builder.Configuration["Authentication:Microsoft:ClientSecret"];
            if (!string.IsNullOrEmpty(microsoftClientId) && !string.IsNullOrEmpty(microsoftClientSecret))
            {
                authentication.AddMicrosoftAccount(options =>
                {
                    options.ClientId = microsoftClientId;
                    options.ClientSecret = microsoftClientSecret;
                });
            }

            builder.Services.AddControllersWithViews();
            builder.Services.AddRazorPages();

            var app = builder.Build();

            if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
            {
                await ApplyMigrationsAsync(app);
            }

            await SeedAdminAsync(app);

            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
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
                pattern: "{controller=Courses}/{action=Index}/{id?}");
            app.MapRazorPages();

            await app.RunAsync();
        }

        /// <summary>
        /// Creates an admin account from SeedAdmin:Email and SeedAdmin:Password when both are
        /// set, and puts it in the Admin role. Off unless those settings exist, so a local run
        /// with no configuration is untouched. docker-compose sets them so the demo has an
        /// account that can reach the admin screens.
        /// </summary>
        private static async Task SeedAdminAsync(WebApplication app)
        {
            var email = app.Configuration["SeedAdmin:Email"];
            var password = app.Configuration["SeedAdmin:Password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            using var scope = app.Services.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            try
            {
                var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

                if (!await roles.RoleExistsAsync("Admin"))
                {
                    await roles.CreateAsync(new IdentityRole("Admin"));
                }

                var user = await users.FindByEmailAsync(email);
                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        UserName = email.Split('@')[0],
                        Email = email,
                        EmailConfirmed = true,
                        FirstName = "Site",
                        LastName = "Admin"
                    };

                    var created = await users.CreateAsync(user, password);
                    if (!created.Succeeded)
                    {
                        logger.LogError("Seeding the admin account failed: {Errors}",
                            string.Join(" ", created.Errors.Select(e => e.Description)));
                        return;
                    }

                    logger.LogInformation("Seeded the admin account {Email}. Change its password before exposing the site.", email);
                }

                if (!await users.IsInRoleAsync(user, "Admin"))
                {
                    await users.AddToRoleAsync(user, "Admin");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Seeding the admin account failed.");
            }
        }

        /// <summary>
        /// Applies the EF Core migrations at startup, retrying while the database container
        /// is still coming up. Off by default; docker-compose turns it on with
        /// Database__MigrateOnStartup=true so a plain `docker compose up` needs no extra step.
        /// </summary>
        private static async Task ApplyMigrationsAsync(WebApplication app)
        {
            const int maxAttempts = 12;

            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    await db.Database.MigrateAsync();
                    logger.LogInformation("Database migrations applied.");
                    return;
                }
                catch (Exception ex) when (attempt < maxAttempts)
                {
                    logger.LogWarning(ex,
                        "Database is not ready yet (attempt {Attempt} of {MaxAttempts}); retrying in 5 seconds.",
                        attempt, maxAttempts);
                    await Task.Delay(TimeSpan.FromSeconds(5));
                }
            }
        }
    }
}
