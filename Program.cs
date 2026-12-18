var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();   // NEW: live updates
builder.Services.AddSession();   // NEW: remembers which doctor is logged in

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

app.UseSession();   // NEW: must be after UseRouting and before MapControllerRoute / MapHub

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=PageLoad}/{id?}");

app.MapHub<ASPCoreProjectHospital.Hubs.AppointmentHub>("/appointmentHub");   // NEW: the live-update address

app.Run();