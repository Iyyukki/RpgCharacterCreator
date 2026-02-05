namespace RPGCharacterCreator.Models
{
    public class Item
    {
        public string Name { get; set; } = string.Empty;
        public ItemType Type { get; set; }
        public ItemRarity Rarity { get; set; }
        public string? Description { get; set; }
    }
}