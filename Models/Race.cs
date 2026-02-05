using System.Collections.Generic;
namespace RPGCharacterCreator.Models
{
    public abstract class Race
    {
        public abstract string Name { get; }
        public abstract int StrengthBonus { get; }
        public abstract int AgilityBonus { get; }
        public abstract int IntelligenceBonus { get; }
        public abstract int ConstitutionBonus { get; }
        public abstract List<ClassType> AllowedClasses { get; }
        public abstract List<Skill> GetRacialSkills();
        public abstract List<Item> GetStartingItems();
    }

    public class Human : Race
    {
        public override string Name => "Humain";
        public override int StrengthBonus => 0;
        public override int AgilityBonus => 0;
        public override int IntelligenceBonus => 0;
        public override int ConstitutionBonus => 1;
        public override List<ClassType> AllowedClasses => new List<ClassType> 
        { 
            ClassType.Warrior, ClassType.Mage, ClassType.Thief, ClassType.Paladin 
        };

        public override List<Skill> GetRacialSkills()
        {
            return new List<Skill>
            {
                new Skill { Name = "Adaptabilité", Description = "Bonus en toutes circonstances" }
            };
        }

        public override List<Item> GetStartingItems()
        {
            return new List<Item>
            {
                new Item { Name = "Épée courte", Type = ItemType.Arme, Rarity = ItemRarity.Commun }
            };
        }
    }

    public class Elf : Race
    {
        public override string Name => "Elfe";
        public override int StrengthBonus => -1;
        public override int AgilityBonus => 2;
        public override int IntelligenceBonus => 2;
        public override int ConstitutionBonus => 0;
        public override List<ClassType> AllowedClasses => new List<ClassType> 
        { 
            ClassType.Mage, ClassType.Thief 
        };

        public override List<Skill> GetRacialSkills()
        {
            return new List<Skill>
            {
                new Skill { Name = "Vision nocturne", Description = "Voir dans l'obscurité" },
                new Skill { Name = "Magie elfique", Description = "Affinité avec la magie" }
            };
        }

        public override List<Item> GetStartingItems()
        {
            return new List<Item>
            {
                new Item { Name = "Arc elfique", Type = ItemType.Arme, Rarity = ItemRarity.Rare },
                new Item { Name = "Potion de mana", Type = ItemType.Potion, Rarity = ItemRarity.Commun }
            };
        }
    }

    public class Dwarf : Race
    {
        public override string Name => "Nain";
        public override int StrengthBonus => 2;
        public override int AgilityBonus => -1;
        public override int IntelligenceBonus => 0;
        public override int ConstitutionBonus => 3;
        public override List<ClassType> AllowedClasses => new List<ClassType> 
        { 
            ClassType.Warrior, ClassType.Paladin 
        };

        public override List<Skill> GetRacialSkills()
        {
            return new List<Skill>
            {
                new Skill { Name = "Résistance naine", Description = "Résistance aux poisons" },
                new Skill { Name = "Maîtrise des haches", Description = "Bonus aux haches" }
            };
        }

        public override List<Item> GetStartingItems()
        {
            return new List<Item>
            {
                new Item { Name = "Hache de guerre", Type = ItemType.Arme, Rarity = ItemRarity.Commun },
                new Item { Name = "Armure lourde", Type = ItemType.Armure, Rarity = ItemRarity.Commun }
            };
        }
    }

    public class Orc : Race
    {
        public override string Name => "Orc";
        public override int StrengthBonus => 3;
        public override int AgilityBonus => 0;
        public override int IntelligenceBonus => -2;
        public override int ConstitutionBonus => 2;
        public override List<ClassType> AllowedClasses => new List<ClassType> 
        { 
            ClassType.Warrior, ClassType.Thief 
        };

        public override List<Skill> GetRacialSkills()
        {
            return new List<Skill>
            {
                new Skill { Name = "Rage", Description = "Force décuplée en combat" }
            };
        }

        public override List<Item> GetStartingItems()
        {
            return new List<Item>
            {
                new Item { Name = "Massue brutale", Type = ItemType.Arme, Rarity = ItemRarity.Commun }
            };
        }
    }
}