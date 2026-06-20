
namespace CvsBenefitsAiAssistant.Api.Models;

public sealed record BenefitsAssistantResponse(
    string MemberId,
    string Question,
    string Answer,
    IEnumerable<Benefit> RelatedBenefits,
    string SafetyNote,
    string[] SuggestedNextActions
);
