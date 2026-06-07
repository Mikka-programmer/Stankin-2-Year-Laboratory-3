using code.Data;
using code.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;   

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LibraryContext>(opt =>
    opt.UseInMemoryDatabase("LibraryDb"));

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();


using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<LibraryContext>();
    if (!ctx.Authors.Any())
    {
        var a1 = new Author { Name = "Dgon Tolkin" };
        var a2 = new Author { Name = "Dgoan Rouling" };
        ctx.Authors.AddRange(a1, a2);

        var c1 = new Category { Name = "Fantasy" };
        var c2 = new Category { Name = "Advanture" };
        var c3 = new Category { Name = "Chilnren's Literature" };
        ctx.Categories.AddRange(c1, c2, c3);

        ctx.Books.AddRange(
            new Book { Title = "Lord of the Rings", Author = a1, Categories = new List<Category> { c1, c2 } },
            new Book { Title = "Harry Potter and the Philosopher's Stone", Author = a2, Categories = new List<Category> { c1, c3 } }
        );

        ctx.SaveChanges();
    }
}

app.Run();
