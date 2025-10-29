using Api.Middleware;
using Application.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Product Management API",
        Version = "v1",
        Description = "API quản lý sản phẩm",
        Contact = new OpenApiContact
        {
            Name = "Hoàng Thiện Quang",
            Email = "Hikariou2134@gmail.com",
            Url = new Uri("https://www.facebook.com/Hikari.Nakamura.2134.0276/")
        }
    });
});
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddSingleton<IProductService, ProductService>();
var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
         c.DocumentTitle = "Product Management API"; // Tiêu đề tab
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Product Management API v1");
        c.RoutePrefix = "CRUD"; //URL truy cập swagger: http://localhost:5170/CRUD

        //Giao diện & chức năng nâng cao
        c.DefaultModelsExpandDepth(-1); //Ẩn phần Models bên dưới
        c.DefaultModelExpandDepth(2); //Mở rộng cấp độ model
        c.DefaultModelRendering(Swashbuckle.AspNetCore.SwaggerUI.ModelRendering.Model);
        c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List); //Thu gọn API list
        c.DisplayRequestDuration(); //Hiện thời gian thực thi API
        c.EnableFilter(); //Thêm ô tìm kiếm API
        c.InjectStylesheet("/swagger-ui/custom.css"); //thêm CSS custom
        c.InjectJavascript("/swagger-ui/custom.js"); //thêm JS custom
    });
}
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
