var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "completePaymentResponse",
    pattern: "completePaymentResponse",
    defaults: new { controller = "Home", action = "CompletePaymentResponse" }
);

app.MapControllerRoute(
    name: "checkout",
    pattern: "{*url}",
    defaults: new { controller = "Home", action = "Checkout" }
);

// (Optional) You can remove the default route below if you only want Checkout
// app.MapControllerRoute(
//     name: "default",
//     pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
