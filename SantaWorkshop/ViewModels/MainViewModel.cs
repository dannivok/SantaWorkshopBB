using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using SantaWorkshop.Models;

namespace SantaWorkshop.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private Workshop _workshop;
        private string _statusText;
        private ObservableCollection<string> _orderLines;
        private ObservableCollection<string> _workbenchLines;
        private ObservableCollection<string> _recipeLines;

        public int Wood
        {
            get { return _workshop.Wood; }
        }

        public int Paint
        {
            get { return _workshop.Paint; }
        }

        public int HoursLeft
        {
            get { return _workshop.HoursLeft; }
        }

        public int Score
        {
            get { return _workshop.Score; }
        }

        public string StatusText
        {
            get { return _statusText; }
            set
            {
                _statusText = value;
                OnPropertyChanged(nameof(StatusText));
            }
        }

        public ObservableCollection<string> OrderLines
        {
            get { return _orderLines; }
        }

        public ObservableCollection<string> WorkbenchLines
        {
            get { return _workbenchLines; }
        }

        public ObservableCollection<string> RecipeLines
        {
            get { return _recipeLines; }
        }

        public RelayCommand GatherWoodCommand { get; }
        public RelayCommand MixedPaintCommand { get; }

        public MainViewModel()
        {
            _workshop = new Workshop();
            _orderLines = new ObservableCollection<string>();
            _workbenchLines = new ObservableCollection<string>();
            _recipeLines = new ObservableCollection<string>();
            FillRecipes();

            GatherWoodCommand = new RelayCommand(GatherWood);

            StatusText = "Welcome to Santa's workshop!";
            Refresh();
        }

        private void MixedPaint()
        {
            if (_workshop.MixedPaint())
            {
                StatusText = "You mixed 1 paint.";
            }
            else
            {
                StatusText = "The day is over, no hours left.";
            }
            Refresh();
        }

        public RelayCommand BuildCarCommand { get; }
        public RelayCommand BuildDollCommand { get; }
        public RelayCommand BuildRobotCommand { get; }
        private void BuildToy(ToyType toy)
        {
            if (_workshop.Build(toy))
            {
                StatusText = _workshop.GetToyName(toy) + " built.";
            }
            else
            {
                StatusText = "Not enough materials or hours left.";
            }
            Refresh();
        }

        /*
         6. feladat: A három építő parancs
• Hozz létre a MainViewModel osztályban 3 property-t: public RelayCommand BuildCarCommand {
get; }, és ugyanígy BuildDollCommand és BuildRobotCommand
• Hozd létre a private void BuildToy(ToyType toy) metódust: hívd meg benne a
_workshop.Build(toy)-t. Siker esetén a StatusText legyen a játék neve
(_workshop.GetToyName(toy)) és utána „ built.” (pl. „Toy car built.”), egyébként „Not enough
materials or hours left.” A metódus végén hívd meg a Refresh()-t
• A konstruktorban mindhárom parancsot lambdával hozd létre, amely a BuildToy-t hívja a
megfelelő értékkel: ToyType.Car, ToyType.Doll, ToyType.Robot
• Kösd a parancsokat a „Build toy car”, a „Build doll” és a „Build robot” gombhoz: az elkészült játék
megjelenik a Workbench listában
A rész végén commitold a változtatásokat.
         */

        private void GatherWood()
        {
            if (_workshop.GatherWood())
            {
                StatusText = "You gathered 2 wood.";
            }
            else
            {
                StatusText = "The day is over, no hours left.";
            }
            Refresh();
        }

        private void FillRecipes()
        {
            ToyType[] types = { ToyType.Car, ToyType.Doll, ToyType.Robot };
            foreach (ToyType toy in types)
            {
                _recipeLines.Add(_workshop.GetToyName(toy) + ": " + _workshop.GetWoodCost(toy) + " wood, "
                    + _workshop.GetPaintCost(toy) + " paint - " + _workshop.GetReward(toy) + " points");
            }
        }

        private void Refresh()
        {
            OnPropertyChanged(nameof(Wood));
            OnPropertyChanged(nameof(Paint));
            OnPropertyChanged(nameof(HoursLeft));
            OnPropertyChanged(nameof(Score));

            _orderLines.Clear();
            foreach (Order order in _workshop.Orders)
            {
                _orderLines.Add(_workshop.GetToyName(order.Toy) + " - " + order.Reward + " points");
            }

            _workbenchLines.Clear();
            foreach (ToyType toy in _workshop.Workbench)
            {
                _workbenchLines.Add(_workshop.GetToyName(toy));
            }
        }
    }
}
