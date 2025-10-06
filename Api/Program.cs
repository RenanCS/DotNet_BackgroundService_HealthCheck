
using IoC;

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.RegisterContainerService(builder.Configuration);

    var app = builder.Build();

    app.RegisterContainerApp();

    app.Run();

}
catch (Exception ex)
{
    Console.WriteLine(ex.ToString());
}