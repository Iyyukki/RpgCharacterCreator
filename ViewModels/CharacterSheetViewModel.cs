using Avalonia.Media.Imaging;
using RPGCharacterCreator.Models;
using System.Collections.ObjectModel;

namespace RPGCharacterCreator.ViewModels
{
    public class CharacterSheetViewModel : ViewModelBase
    {
        private readonly Character _character;

        public CharacterSheetViewModel(Character character)
        {
            _character = character;
            Skills = new ObservableCollection<Skill>(_character.Skills);
            Items = new ObservableCollection<Item>(_character.Inventory.Items);

            if (!string.IsNullOrEmpty(_character.ImagePath))
            {
                try
                {
                    CharacterImage = new Bitmap(_character.ImagePath);
                }
                catch { /* Ignorer si erreur */ }
            }
        }

        public Bitmap? CharacterImage { get; }

        public string CharacterName => _character.Name;
        public string? RaceName => _character.Race?.Name;
        public string? ClassName => _character.Class?.Name;
        
        public int Strength => _character.Attributes.Strength;
        public int Agility => _character.Attributes.Agility;
        public int Intelligence => _character.Attributes.Intelligence;
        public int Constitution => _character.Attributes.Constitution;
        public int Wisdom => _character.Attributes.Wisdom;
        public int Charisma => _character.Attributes.Charisma;

        public ObservableCollection<Skill> Skills { get; }
        public ObservableCollection<Item> Items { get; }
    }
}