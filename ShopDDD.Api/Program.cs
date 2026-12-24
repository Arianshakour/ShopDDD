using Microsoft.EntityFrameworkCore;
using ShopDDD.Domain.Entities;
using ShopDDD.Domain.ValueObjects;
using ShopDDD.Persistance.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<ShopDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("ShopDbContext")));


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<ShopDbContext>();

    var customer = dbContext.Customers.Include(c => c.Addresses).FirstOrDefault(x => x.Id == 1);

    if (customer is not null)
    {
        Console.WriteLine(customer.FirstName);

        foreach (var address in customer.Addresses)
        {
            Console.WriteLine(address.City);
            Console.WriteLine(address.Street);
        }
    }

    //var oldAddress = customer.Addresses
    //.First(a => a.City == "Tehran");

    //var newAddress = Address.Create(
    //    "Tehran",
    //    "Vanak",
    //    "111111");

    //customer.ChangeAddress(oldAddress, newAddress);
    var addressToRemove = customer.Addresses
    .First(a => a.City == "Shiraz");

    customer.RemoveAddress(addressToRemove);


    customer.AddAddress(Address.Create("Shiraz", "Zand", "555555"));
    dbContext.SaveChanges();

}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
