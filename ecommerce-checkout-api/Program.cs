using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;
using Stripe;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"] ?? "sk_test_placeholder";

var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();

var carts = new List<Cart>();
var orders = new List<Order>();

app.MapPost("/cart", (string userId) => { var cart = new Cart { UserId = userId }; carts.Add(cart); return Results.Created($"/cart/{cart.Id}", cart); });
app.MapPost("/cart/{cartId:guid}/items", (Guid cartId, CartItem item) =>
{
    var cart = carts.FirstOrDefault(c => c.Id == cartId);
    if (cart is null) return Results.NotFound();
    item.CartId = cartId;
    cart.Items.Add(item);
    return Results.Ok(cart);
});
app.MapGet("/cart/{cartId:guid}", (Guid cartId) => carts.FirstOrDefault(c => c.Id == cartId) is { } cart ? Results.Ok(cart) : Results.NotFound());

app.MapPost("/checkout/{cartId:guid}", async (Guid cartId) =>
{
    var cart = carts.FirstOrDefault(c => c.Id == cartId);
    if (cart is null) return Results.NotFound();
    var total = cart.Items.Sum(i => i.Price * i.Quantity);
    var paymentIntentService = new PaymentIntentService();
    var intent = await paymentIntentService.CreateAsync(new PaymentIntentCreateOptions
    {
        Amount = (long)(total * 100),
        Currency = "usd",
        AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions { Enabled = true }
    });
    var order = new Order
    {
        UserId = cart.UserId, Total = total,
        Items = cart.Items.Select(i => new OrderItem { ProductName = i.ProductName, Price = i.Price, Quantity = i.Quantity }).ToList(),
        StripePaymentIntentId = intent.Id
    };
    orders.Add(order);
    return Results.Ok(new { order.Id, ClientSecret = intent.ClientSecret, order.Total });
});

app.MapPost("/webhooks/stripe", async (HttpContext ctx) =>
{
    var payload = await new StreamReader(ctx.Request.Body).ReadToEndAsync();
    var sig = ctx.Request.Headers["Stripe-Signature"].FirstOrDefault();
    try
    {
        var evt = EventUtility.ConstructEvent(payload, sig, "whsec_placeholder");
        if (evt.Type == "payment_intent.succeeded")
        {
            var pi = evt.Data.Object as PaymentIntent;
            var order = orders.FirstOrDefault(o => o.StripePaymentIntentId == pi?.Id);
            if (order is not null) order.Status = OrderStatus.Paid;
        }
        return Results.Ok();
    }
    catch { return Results.BadRequest(); }
}).DisableAntiforgery();

app.Run();
