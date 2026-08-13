using CVOptimizerAI.Domain.Common;
using CVOptimizerAI.Domain.Enums;
using CVOptimizerAI.Domain.Exceptions;

namespace CVOptimizerAI.Domain.ValueObjects;

public class Skill : ValueObject
{
    public string Name { get; }
    public SkillCategory Category { get; }
    public string? Level { get; }

    public Skill(string name, SkillCategory category = SkillCategory.Technical, string? level = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("O nome da competência/habilidade é obrigatório.");

        Name = name.Trim();
        Category = category;
        Level = level?.Trim();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Name.ToLowerInvariant();
        yield return Category;
    }
}
