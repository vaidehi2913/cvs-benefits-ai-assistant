
using CvsBenefitsAiAssistant.Api.Services;

namespace CvsBenefitsAiAssistant.Tests;

public sealed class BenefitsRepositoryTests
{
    [Fact]
    public void KnownMember_ReturnsEligibleBenefits()
    {
        var repository = new InMemoryBenefitsRepository();
        var benefits = repository.GetEligibleBenefits("M1001");
        Assert.NotEmpty(benefits);
    }

    [Fact]
    public void UnknownMember_ReturnsEmptyBenefits()
    {
        var repository = new InMemoryBenefitsRepository();
        var benefits = repository.GetEligibleBenefits("UNKNOWN");
        Assert.Empty(benefits);
    }
}
