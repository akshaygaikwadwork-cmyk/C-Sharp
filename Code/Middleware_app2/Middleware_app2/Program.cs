namespace Middleware_app2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            //app.MapGet("/", () => "Hello World!");

            app.Use(async (context , next) =>
            {
                await context.Response.WriteAsync("\n 1st middleware request ");
                await next();
                await context.Response.WriteAsync("\n 1st middleware response ");
            });

            app.Use(async (context ,next) =>
            {
                await context.Response.WriteAsync("\n 2nd middleware request");
                await next();
                await context.Response.WriteAsync("\n 2nd middleware response");
            });

            app.Run(async(context) =>
            {
                await context.Response.WriteAsync("\n3rd middleware");
            });

            app.Run();
        }
    }
}
