using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Avalonia.Media.Imaging;
using RPGCharacterCreator.Models;

namespace RPGCharacterCreator.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private Character _character;
        private Race? _selectedRace;
        private CharacterClass? _selectedClass;
        private Item? _selectedInventoryItem;
        private Skill? _selectedSkill;
        private int _availablePoints;
        private bool _canRollDice = true;
        private bool _isAllocationEnabled; 
        private readonly Random _random;

        private Bitmap? _characterBitmap;

        public MainWindowViewModel()
        {
            _character = new Character();
            _random = new Random();
            Races = new ObservableCollection<Race> { new Human(), new Elf(), new Dwarf(), new Orc() };
            AllClasses = new ObservableCollection<CharacterClass> { new Warrior(), new Mage(), new Thief(), new Paladin() };
            AvailableClasses = new ObservableCollection<CharacterClass>();
            AvailableSkills = new ObservableCollection<Skill>();
            InventoryItems = new ObservableCollection<Item>();

            RollDiceCommand = new RelayCommand(RollDice, () => _canRollDice);
            ResetCommand = new RelayCommand(Reset);
            ShowCharacterSheetCommand = new RelayCommand(ShowCharacterSheet, CanShowCharacterSheet);
            IsAllocationEnabled = false;
        }

        public Bitmap? CharacterBitmap
        {
            get => _characterBitmap;
            set => SetProperty(ref _characterBitmap, value);
        }

        public void LoadCharacterImage(string path)
        {
            try
            {
                _character.ImagePath = path;
                CharacterBitmap = new Bitmap(path);
            }
            catch (Exception)
            {
                CharacterBitmap = null;
            }
        }


        private void Reset()
        {
            CharacterName = string.Empty;
            SelectedRace = null;
            SelectedClass = null;
            SelectedInventoryItem = null;
            SelectedSkill = null;
            
            CharacterBitmap = null;
            
            _character = new Character();
            
            OnPropertyChanged(nameof(Strength)); OnPropertyChanged(nameof(Agility));
            OnPropertyChanged(nameof(Intelligence)); OnPropertyChanged(nameof(Constitution));
            OnPropertyChanged(nameof(Wisdom)); OnPropertyChanged(nameof(Charisma));
            
            AvailablePoints = 0;
            AvailableSkills.Clear();
            InventoryItems.Clear();
            
            _canRollDice = true;
            IsAllocationEnabled = false;
            
            (RollDiceCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (ShowCharacterSheetCommand as RelayCommand)?.RaiseCanExecuteChanged();
            
            UpdateAllStatsUi();
        }


        private void ShowCharacterSheet()
        {
            _character.Skills.Clear();
            if (SelectedSkill != null) _character.Skills.Add(SelectedSkill);

            _character.Inventory.Items.Clear();
            if (SelectedInventoryItem != null) _character.Inventory.AddItem(SelectedInventoryItem);

            var sheet = new Views.CharacterSheetWindow
            {
                DataContext = new CharacterSheetViewModel(_character)
            };
            sheet.Show();
        }
        
         public bool IsAllocationEnabled
        {
            get => _isAllocationEnabled;
            set => SetProperty(ref _isAllocationEnabled, value);
        }

        public ObservableCollection<Race> Races { get; }
        public ObservableCollection<CharacterClass> AllClasses { get; }
        public ObservableCollection<CharacterClass> AvailableClasses { get; }
        public ObservableCollection<Skill> AvailableSkills { get; }
        public ObservableCollection<Item> InventoryItems { get; }

        public string CharacterName
        {
            get => _character.Name;
            set
            {
                if (_character.Name != value)
                {
                    _character.Name = value;
                    OnPropertyChanged();
                    (ShowCharacterSheetCommand as RelayCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        public Race? SelectedRace
        {
            get => _selectedRace;
            set
            {
                if (SetProperty(ref _selectedRace, value))
                {
                    _character.Race = value;
                    UpdateAvailableClasses();
                    UpdateCharacterStats();
                    (ShowCharacterSheetCommand as RelayCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        public CharacterClass? SelectedClass
        {
            get => _selectedClass;
            set
            {
                if (SetProperty(ref _selectedClass, value))
                {
                    _character.Class = value;
                    UpdateAvailableSkills();
                    UpdateInventory();
                    UpdateCharacterStats();
                    (ShowCharacterSheetCommand as RelayCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        public Item? SelectedInventoryItem
        {
            get => _selectedInventoryItem;
            set
            {
                if (SetProperty(ref _selectedInventoryItem, value))
                {
                    (ShowCharacterSheetCommand as RelayCommand)?.RaiseCanExecuteChanged();
                }
            }
        }
        
        public Skill? SelectedSkill
        {
            get => _selectedSkill;
            set
            {
                if (SetProperty(ref _selectedSkill, value))
                {
                    (ShowCharacterSheetCommand as RelayCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        public int AvailablePoints
        {
            get => _availablePoints;
            set => SetProperty(ref _availablePoints, value);
        }
        
        public int MaxStrength => Strength + RemainingPoints;
        public int MaxAgility => Agility + RemainingPoints;
        public int MaxIntelligence => Intelligence + RemainingPoints;
        public int MaxConstitution => Constitution + RemainingPoints;
        public int MaxWisdom => Wisdom + RemainingPoints;
        public int MaxCharisma => Charisma + RemainingPoints;

        public int Strength
        {
            get => _character.Attributes.Strength;
            set
            {
                if (_character.Attributes.Strength != value)
                {
                    _character.Attributes.Strength = value;
                    OnPropertyChanged();
                    UpdateAllStatsUi();
                }
            }
        }
        public int Agility
        {
            get => _character.Attributes.Agility;
            set
            {
                if (_character.Attributes.Agility != value)
                {
                    _character.Attributes.Agility = value;
                    OnPropertyChanged();
                    UpdateAllStatsUi();
                }
            }
        }
        public int Intelligence
        {
            get => _character.Attributes.Intelligence;
            set
            {
                if (_character.Attributes.Intelligence != value)
                {
                    _character.Attributes.Intelligence = value;
                    OnPropertyChanged();
                    UpdateAllStatsUi();
                }
            }
        }
        public int Constitution
        {
            get => _character.Attributes.Constitution;
            set
            {
                if (_character.Attributes.Constitution != value)
                {
                    _character.Attributes.Constitution = value;
                    OnPropertyChanged();
                    UpdateAllStatsUi();
                }
            }
        }
        public int Wisdom
        {
            get => _character.Attributes.Wisdom;
            set
            {
                if (_character.Attributes.Wisdom != value)
                {
                    _character.Attributes.Wisdom = value;
                    OnPropertyChanged();
                    UpdateAllStatsUi();
                }
            }
        }
        public int Charisma
        {
            get => _character.Attributes.Charisma;
            set
            {
                if (_character.Attributes.Charisma != value)
                {
                    _character.Attributes.Charisma = value;
                    OnPropertyChanged();
                    UpdateAllStatsUi();
                }
            }
        }
        
        private void UpdateAllStatsUi()
        {
            OnPropertyChanged(nameof(UsedPoints));
            OnPropertyChanged(nameof(RemainingPoints));
            
            OnPropertyChanged(nameof(TotalStrength));
            OnPropertyChanged(nameof(TotalAgility));
            OnPropertyChanged(nameof(TotalIntelligence));
            OnPropertyChanged(nameof(TotalConstitution));
            OnPropertyChanged(nameof(TotalWisdom));
            OnPropertyChanged(nameof(TotalCharisma));

            OnPropertyChanged(nameof(MaxStrength));
            OnPropertyChanged(nameof(MaxAgility));
            OnPropertyChanged(nameof(MaxIntelligence));
            OnPropertyChanged(nameof(MaxConstitution));
            OnPropertyChanged(nameof(MaxWisdom));
            OnPropertyChanged(nameof(MaxCharisma));
            
            (ShowCharacterSheetCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }

        public int TotalStrength => Strength + (SelectedRace?.StrengthBonus ?? 0) + (SelectedClass?.StrengthBonus ?? 0);
        public int TotalAgility => Agility + (SelectedRace?.AgilityBonus ?? 0) + (SelectedClass?.AgilityBonus ?? 0);
        public int TotalIntelligence => Intelligence + (SelectedRace?.IntelligenceBonus ?? 0) + (SelectedClass?.IntelligenceBonus ?? 0);
        public int TotalConstitution => Constitution + (SelectedRace?.ConstitutionBonus ?? 0);
        public int TotalWisdom => Wisdom;
        public int TotalCharisma => Charisma;

        public int UsedPoints => Strength + Agility + Intelligence + Constitution + Wisdom + Charisma;
        public int RemainingPoints => AvailablePoints - UsedPoints;

        public ICommand RollDiceCommand { get; }
        public ICommand ResetCommand { get; }
        public ICommand ShowCharacterSheetCommand { get; }

        private void RollDice()
        {
            _character.Attributes = new Attributes();
            
            OnPropertyChanged(nameof(Strength)); OnPropertyChanged(nameof(Agility));
            OnPropertyChanged(nameof(Intelligence)); OnPropertyChanged(nameof(Constitution));
            OnPropertyChanged(nameof(Wisdom)); OnPropertyChanged(nameof(Charisma));
            
            AvailablePoints = _random.Next(15, 31);
            _canRollDice = false;
            IsAllocationEnabled = true;
            
            (RollDiceCommand as RelayCommand)?.RaiseCanExecuteChanged();
            OnPropertyChanged(nameof(AvailablePoints));
            UpdateAllStatsUi();
        }

        private void UpdateAvailableClasses()
        {
            AvailableClasses.Clear();
            if (SelectedRace != null)
            {
                foreach (var classType in SelectedRace.AllowedClasses)
                {
                    var c = AllClasses.FirstOrDefault(x => x.GetType().Name == classType.ToString());
                    if (c != null) AvailableClasses.Add(c);
                }
            }
            if (SelectedClass != null && !AvailableClasses.Contains(SelectedClass)) SelectedClass = null;
        }

        private void UpdateAvailableSkills()
        {
            AvailableSkills.Clear();
            if (_character.Race != null || _character.Class != null)
                foreach (var skill in _character.GetAvailableSkills()) AvailableSkills.Add(skill);
        }
        
        private void UpdateInventory()
        {
            InventoryItems.Clear();
            SelectedInventoryItem = null;

            if (_character.Race != null)
                foreach (var item in _character.Race.GetStartingItems()) InventoryItems.Add(item);

            if (_character.Class != null)
                foreach (var item in _character.Class.GetClassItems()) InventoryItems.Add(item);
        }

        private void UpdateCharacterStats()
        {
           UpdateAllStatsUi();
        }

        private bool CanShowCharacterSheet()
        {
            return !string.IsNullOrWhiteSpace(CharacterName) && 
                   SelectedRace != null && 
                   SelectedClass != null &&
                   SelectedInventoryItem != null &&
                   SelectedSkill != null && 
                   AvailablePoints > 0 &&
                   RemainingPoints == 0;
        }
    }
}