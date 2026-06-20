
namespace CvsBenefitsAiAssistant.Api.Models;

public sealed record Member(
    string Id,
    string Name,
    int Age,
    string PlanType,
    string State,
    bool HasChronicCondition,
    bool IsCaregiverSupported
);
