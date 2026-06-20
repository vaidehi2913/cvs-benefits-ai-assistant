
namespace CvsBenefitsAiAssistant.Api.Models;

public sealed record Benefit(
    string Id,
    string Name,
    string Category,
    string Description,
    string EligibilityRule,
    decimal AnnualAllowance,
    string[] SupportedChannels
);
