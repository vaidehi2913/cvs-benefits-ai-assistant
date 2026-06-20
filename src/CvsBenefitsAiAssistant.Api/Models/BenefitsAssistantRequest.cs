
namespace CvsBenefitsAiAssistant.Api.Models;

public sealed record BenefitsAssistantRequest(
    string MemberId,
    string Question
);
