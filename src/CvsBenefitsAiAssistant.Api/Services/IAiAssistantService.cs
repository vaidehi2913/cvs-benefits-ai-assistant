
using CvsBenefitsAiAssistant.Api.Models;

namespace CvsBenefitsAiAssistant.Api.Services;

public interface IAiAssistantService
{
    Task<BenefitsAssistantResponse> AnswerQuestionAsync(BenefitsAssistantRequest request);
}
