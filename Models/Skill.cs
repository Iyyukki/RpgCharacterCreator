namespace RPGCharacterCreator.Models
{
    public class Skill
    {
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;

        public override bool Equals(object? obj)
        {
            if (obj is Skill skill)
                return skill.Name == Name;
            return false;
        }

        public override int GetHashCode()
        {
            return Name.GetHashCode();
        }
    }
}