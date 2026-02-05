using System.Collections.Generic;
using System.Linq;

namespace RPGCharacterCreator.Models
{
    public class Character
    {
        public string Name { get; set; } = string.Empty;
        public Race? Race { get; set; }
        public CharacterClass? Class { get; set; }
        public Attributes Attributes { get; set; }
        public List<Skill> Skills { get; set; }
        public Inventory Inventory { get; set; }
        
        public string? ImagePath { get; set; }

        public Character()
        {
            Attributes = new Attributes();
            Skills = new List<Skill>();
            Inventory = new Inventory();
        }

        public void ApplyRacialBonuses()
        {
            if (Race != null)
            {
                Attributes.Strength += Race.StrengthBonus;
                Attributes.Agility += Race.AgilityBonus;
                Attributes.Intelligence += Race.IntelligenceBonus;
                Attributes.Constitution += Race.ConstitutionBonus;
            }
        }

        public void ApplyClassBonuses()
        {
            if (Class != null)
            {
                Attributes.Strength += Class.StrengthBonus;
                Attributes.Agility += Class.AgilityBonus;
                Attributes.Intelligence += Class.IntelligenceBonus;
            }
        }

        public List<Skill> GetAvailableSkills()
        {
            var skills = new List<Skill>();
            if (Race != null) skills.AddRange(Race.GetRacialSkills());
            if (Class != null) skills.AddRange(Class.GetClassSkills());
            return skills.Distinct().ToList();
        }
    }
}