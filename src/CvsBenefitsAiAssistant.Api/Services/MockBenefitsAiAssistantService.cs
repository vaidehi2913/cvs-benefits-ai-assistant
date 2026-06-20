
using CvsBenefitsAiAssistant.Api.Models;

namespace CvsBenefitsAiAssistant.Api.Services;

public sealed class MockBenefitsAiAssistantService : IAiAssistantService
{
    private readonly IBenefitsRepository _repository;

    public MockBenefitsAiAssistantService(IBenefitsRepository repository)
    {
        _repository = repository;
    }

    public Task<BenefitsAssistantResponse> AnswerQuestionAsync(BenefitsAssistantRequest request)
    {
        var eligibleBenefits = _repository.GetEligibleBenefits(request.MemberId).ToList();

        var relatedBenefits = eligibleBenefits
            .Where(b => request.Question.Contains(b.Category, StringComparison.OrdinalIgnoreCase)
                     || request.Question.Contains(b.Name, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (!relatedBenefits.Any())
        {
            relatedBenefits = eligibleBenefits.Take(3).ToList();
        }

        var answer = relatedBenefits.Any()
            ? $"Based on sample eligibility data, this member may have access to {string.Join(", ", relatedBenefits.Select(b => b.Name))}. Final eligibility should be confirmed against official plan rules."
            : "No related benefits were found for this sample member.";

        return Task.FromResult(new BenefitsAssistantResponse(
            request.MemberId,
            request.Question,
            answer,
            relatedBenefits,
            "Portfolio demo only. This is not medical, legal, or benefits advice.",
            new[]
            {
                "Confirm eligibility against official plan documents.",
                "Route complex questions to a benefits specialist.",
                "Log unanswered questions for future AI improvement."
            }
        ));
    }
}
