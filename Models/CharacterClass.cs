using System.Collections.Generic;

namespace RPGCharacterCreator.Models
{
    public abstract class CharacterClass
    {
        public abstract string Name { get; }
        public abstract int StrengthBonus { get; }
        public abstract int AgilityBonus { get; }
        public abstract int IntelligenceBonus { get; }
        public abstract List<Skill> GetClassSkills();
        public abstract List<Item> GetClassItems();
    }

    public class Warrior : CharacterClass
    {
        public override string Name => "Guerrier";
        public override int StrengthBonus => 3;
        public override int AgilityBonus => 1;
        public override int IntelligenceBonus => 0;

        public override List<Skill> GetClassSkills()
        {
            return new List<Skill>
            {
                new Skill { Name = "Coup puissant", Description = "Attaque dévastatrice" },
                new Skill { Name = "Bouclier", Description = "Défense améliorée" }
            };
        }

        public override List<Item> GetClassItems()
        {
            return new List<Item>
            {
                new Item { Name = "Épée longue", Type = ItemType.Arme, Rarity = ItemRarity.Rare }
            };
        }
    }

    public class Mage : CharacterClass
    {
        public override string Name => "Mage";
        public override int StrengthBonus => 0;
        public override int AgilityBonus => 0;
        public override int IntelligenceBonus => 4;

        public override List<Skill> GetClassSkills()
        {
            return new List<Skill>
            {
                new Skill { Name = "Boule de feu", Description = "Sort de feu" },
                new Skill { Name = "Bouclier magique", Description = "Protection magique" },
                new Skill { Name = "Téléportation", Description = "Déplacement instantané" }
            };
        }

        public override List<Item> GetClassItems()
        {
            return new List<Item>
            {
                new Item { Name = "Bâton de mage", Type = ItemType.Arme, Rarity = ItemRarity.Rare },
                new Item { Name = "Grimoire ancien", Type = ItemType.Livre, Rarity = ItemRarity.Epique }
            };
        }
    }

    public class Thief : CharacterClass
    {
        public override string Name => "Voleur";
        public override int StrengthBonus => 0;
        public override int AgilityBonus => 4;
        public override int IntelligenceBonus => 1;

        public override List<Skill> GetClassSkills()
        {
            return new List<Skill>
            {
                new Skill { Name = "Furtivité", Description = "Se déplacer sans bruit" },
                new Skill { Name = "Crochetage", Description = "Ouvrir les serrures" },
                new Skill { Name = "Coup critique", Description = "Attaque sournoise" }
            };
        }

        public override List<Item> GetClassItems()
        {
            return new List<Item>
            {
                new Item { Name = "Dagues jumelles", Type = ItemType.Arme, Rarity = ItemRarity.Rare },
                new Item { Name = "Outils de crochetage", Type = ItemType.Charme, Rarity = ItemRarity.Commun }
            };
        }
    }

    public class Paladin : CharacterClass
    {
        public override string Name => "Paladin";
        public override int StrengthBonus => 2;
        public override int AgilityBonus => 0;
        public override int IntelligenceBonus => 2;

        public override List<Skill> GetClassSkills()
        {
            return new List<Skill>
            {
                new Skill { Name = "Soin divin", Description = "Soigner les alliés" },
                new Skill { Name = "Châtiment sacré", Description = "Dégâts sacrés" },
                new Skill { Name = "Aura de protection", Description = "Protection de groupe" }
            };
        }

        public override List<Item> GetClassItems()
        {
            return new List<Item>
            {
                new Item { Name = "Épée sacrée", Type = ItemType.Arme, Rarity = ItemRarity.Epique },
                new Item { Name = "Symbole sacré", Type = ItemType.Charme, Rarity = ItemRarity.Rare }
            };
        }
    }
}