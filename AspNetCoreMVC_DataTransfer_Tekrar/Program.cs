var builder = WebApplication.CreateBuilder(args);
//Web uygulamalar için kullanýlacak olab çekirdek iþlem


//Services
builder.Services.AddMvc();


//apps 
var app = builder.Build();

//Hangi controller içerisine istek yönlendirilecek

app.UseRouting();//URL tarafýndan controllera gönderilecek istekleri temsil edecek

app.UseEndpoints(x =>
{
    x.MapDefaultControllerRoute();
});

app.Run();