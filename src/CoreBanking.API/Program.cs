namespace CoreBanking.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Kestrel for Docker: HTTP on port 80 only
            builder.WebHost.ConfigureKestrel(options =>
            {
                options.ListenAnyIP(80);
            });

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Optional: show app name
            var appName = builder.Configuration.GetValue<string>("Application:Name") ?? "CoreBanking.API";
            app.Logger.LogInformation("Starting {appName}...", appName);

            // Health endpoint
            app.MapGet("/health", () => Results.Ok(new { status = "healthy", app = appName }))
               .WithName("HealthCheck");

            app.MapGet("/", () => Results.Ok($"{appName} running"));

            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
