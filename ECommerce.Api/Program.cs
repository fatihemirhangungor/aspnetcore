using ECommerce.Api.Middlewares;
using ECommerce.Api.Options;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<ShopSettingsOption>(builder.Configuration.GetSection(ShopSettingsOption.ShopSettings));
var app = builder.Build();
app.Logger.LogInformation("Aktif para birimi: {Currency}", app.Configuration["ShopSettings:Currency"]);
// app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<LoggingMiddleware>();
app.Run();