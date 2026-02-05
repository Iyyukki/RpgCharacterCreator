namespace RPGCharacterCreator.Models
{
    public class Attributes
    {
        public int Strength { get; set; }
        public int Agility { get; set; }
        public int Intelligence { get; set; }
        public int Constitution { get; set; }
        public int Wisdom { get; set; }
        public int Charisma { get; set; }

        public int TotalPoints => Strength + Agility + Intelligence + Constitution + Wisdom + Charisma;
    }
}