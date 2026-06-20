
using CvsBenefitsAiAssistant.Api.Models;
using CvsBenefitsAiAssistant.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IBenefitsRepository, InMemoryBenefitsRepository>();
builder.Services.AddSingleton<IAiAssistantService, MockBenefitsAiAssistantService>();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthChecks("/health");

app.MapGet("/", () => Results.Ok(new
{
    service = "CVS Supplemental Benefits AI Assistant",
    purpose = "Portfolio project demonstrating AI adoption, benefits-domain APIs, and cloud-native engineering practices."
}));

app.MapGet("/api/benefits", (IBenefitsRepository repository) =>
{
    return Results.Ok(repository.GetAllBenefits());
});

app.MapGet("/api/members/{memberId}/benefits", (string memberId, IBenefitsRepository repository) =>
{
    var benefits = repository.GetEligibleBenefits(memberId);
    return benefits.Any() ? Results.Ok(benefits) : Results.NotFound();
});

app.MapPost("/api/assistant/ask", async (BenefitsAssistantRequest request, IAiAssistantService assistant) =>
{
    if (string.IsNullOrWhiteSpace(request.MemberId) || string.IsNullOrWhiteSpace(request.Question))
    {
        return Results.BadRequest(new { message = "memberId and question are required." });
    }

    return Results.Ok(await assistant.AnswerQuestionAsync(request));
});

app.Run();

public partial class Program { }
