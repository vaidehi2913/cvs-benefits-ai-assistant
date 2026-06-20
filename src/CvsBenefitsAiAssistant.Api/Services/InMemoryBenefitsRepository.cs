
using CvsBenefitsAiAssistant.Api.Models;

namespace CvsBenefitsAiAssistant.Api.Services;

public sealed class InMemoryBenefitsRepository : IBenefitsRepository
{
    private readonly List<Member> _members = new()
    {
        new Member("M1001", "Sample Member One", 67, "Medicare Advantage", "CA", true, false),
        new Member("M1002", "Sample Member Two", 45, "Commercial", "TX", false, true),
        new Member("M1003", "Sample Member Three", 72, "Medicare Advantage", "FL", true, true)
    };

    private readonly List<Benefit> _benefits = new()
    {
        new Benefit("B001", "Dental Supplemental Benefit", "Dental", "Preventive and routine dental services.", "Available for selected plans.", 1500, new[] { "Web", "Mobile", "Contact Center" }),
        new Benefit("B002", "Vision Supplemental Benefit", "Vision", "Annual eye exams and eyewear allowance.", "Available for selected Medicare Advantage plans.", 300, new[] { "Web", "Mobile" }),
        new Benefit("B003", "Over-the-Counter Allowance", "OTC", "Quarterly allowance for approved OTC health items.", "Available based on plan design.", 480, new[] { "Web", "Mobile", "Retail" }),
        new Benefit("B004", "Transportation Support", "Care Support", "Transportation for approved healthcare visits.", "Available for qualifying members.", 600, new[] { "Web", "Contact Center" })
    };

    public IEnumerable<Benefit> GetAllBenefits() => _benefits;

    public Member? GetMember(string memberId) =>
        _members.FirstOrDefault(m => string.Equals(m.Id, memberId, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<Benefit> GetEligibleBenefits(string memberId)
    {
        var member = GetMember(memberId);

        if (member is null)
        {
            return Enumerable.Empty<Benefit>();
        }

        return _benefits.Where(benefit =>
            member.PlanType.Contains("Medicare", StringComparison.OrdinalIgnoreCase)
            || benefit.Category is "Dental" or "OTC"
            || member.IsCaregiverSupported && benefit.Category == "Care Support");
    }
}
