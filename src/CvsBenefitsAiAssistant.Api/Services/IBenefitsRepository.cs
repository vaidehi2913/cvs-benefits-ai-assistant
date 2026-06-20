
using CvsBenefitsAiAssistant.Api.Models;

namespace CvsBenefitsAiAssistant.Api.Services;

public interface IBenefitsRepository
{
    IEnumerable<Benefit> GetAllBenefits();
    IEnumerable<Benefit> GetEligibleBenefits(string memberId);
    Member? GetMember(string memberId);
}
