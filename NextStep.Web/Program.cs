using NextStep.Web.Components;
using Microsoft.EntityFrameworkCore;
using NextStep.Web.Data;
using NextStep.Web.Interfaces;
using NextStep.Web.Repositories;
using NextStep.Web.Services;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register the database context factory
builder.Services.AddDbContextFactory<NextStepDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Register repository and service.
builder.Services.AddScoped<IOpportunityRepository, OpportunityRepository>();

builder.Services.AddScoped<OpportunityService>();

builder.Services.AddScoped<IStudentProfileRepository, StudentProfileRepository>();

builder.Services.AddScoped<StudentProfileService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
