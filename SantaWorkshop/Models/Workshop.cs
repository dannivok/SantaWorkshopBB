using System;
using System.Collections.Generic;

namespace SantaWorkshop.Models
{
    public class Workshop
    {
        private int _wood;
        private int _paint;
        private int _hoursLeft;
        private int _score;
        private List<ToyType> _workbench;
        private List<Order> _orders;
        private Random _random;

        public int Wood
        {
            get { return _wood; }
            set { _wood = value; }
        }

        public int Paint
        {
            get { return _paint; }
            set { _paint = value; }
        }

        public int HoursLeft
        {
            get { return _hoursLeft; }
            set { _hoursLeft = value; }
        }

        public int Score
        {
            get { return _score; }
            set { _score = value; }
        }

        public List<ToyType> Workbench
        {
            get { return _workbench; }
        }

        public List<Order> Orders
        {
            get { return _orders; }
        }

        public Workshop()
        {
            _random = new Random();
            _workbench = new List<ToyType>();
            _orders = new List<Order>();
            Wood = 0;
            Paint = 0;
            HoursLeft = 20;
            Score = 0;
            AddRandomOrder();
            AddRandomOrder();
            AddRandomOrder();
        }

        public bool GatherWood()
        {
            if (HoursLeft == 0)
            {
                return false;
            }
            Wood += 2;
            HoursLeft -= 1;
            return true;
        }

        public bool CanBuild(ToyType toy)
        {
            return HoursLeft > 0 && Wood >= GetWoodCost(toy) && Paint >= GetPaintCost(toy);
        }

        public bool Build(ToyType toy)
        {
            if (!CanBuild(toy))
            {
                return false;
            }
            Wood -= GetWoodCost(toy);
            Paint -= GetPaintCost(toy);
            _workbench.Add(toy);
            HoursLeft -= 1;
            return true;
        }

        /*
         * 4. feladat: Építhető-e a játék?
• Hozd létre a Workshop osztályban a public bool CanBuild(ToyType toy) metódust. A
költségeket a kész GetWoodCost(ToyType toy) és GetPaintCost(ToyType toy) metódus adja
meg
• Adj vissza true-t, ha van még munkaóra (a HoursLeft nagyobb, mint 0), és van elég alapanyag: a
Wood legalább GetWoodCost(toy), a Paint legalább GetPaintCost(toy). Egyébként adj vissza
false-t

• Pontosan annyi alapanyag is elég: 2 fával és 1 festékkel a kisautó (ToyType.Car) már építhető
5. feladat: Építés
• Készíts a Workshop osztályba egy public bool Build(ToyType toy) metódust
• Ha a CanBuild(toy) értéke false, ne változtass semmit, és adj vissza false-t
• Egyébként vond le a Wood-ból és a Paint-ből a játék költségét, add hozzá a játékot a _workbench
listához, csökkentsd a HoursLeft-et 1-gyel, és adj vissza true-t
         */
        public bool MixedPaint()
        {
            if (HoursLeft == 0)
            {
                return false;
            }
            Paint ++;
            HoursLeft -= 1;
            return true;
        }

        public int GetWoodCost(ToyType toy)
        {
            switch (toy)
            {
                case ToyType.Car:
                    return 2;
                case ToyType.Doll:
                    return 1;
                case ToyType.Robot:
                    return 3;
                default:
                    return 0;
            }
        }

        public int GetPaintCost(ToyType toy)
        {
            switch (toy)
            {
                case ToyType.Car:
                    return 1;
                case ToyType.Doll:
                    return 2;
                case ToyType.Robot:
                    return 3;
                default:
                    return 0;
            }
        }

        public int GetReward(ToyType toy)
        {
            switch (toy)
            {
                case ToyType.Car:
                    return 10;
                case ToyType.Doll:
                    return 10;
                case ToyType.Robot:
                    return 25;
                default:
                    return 0;
            }
        }

        public string GetToyName(ToyType toy)
        {
            switch (toy)
            {
                case ToyType.Car:
                    return "Toy car";
                case ToyType.Doll:
                    return "Doll";
                case ToyType.Robot:
                    return "Robot";
                default:
                    return "";
            }
        }

        private void AddRandomOrder()
        {
            ToyType[] types = { ToyType.Car, ToyType.Doll, ToyType.Robot };
            ToyType toy = types[_random.Next(types.Length)];
            _orders.Add(new Order(toy, GetReward(toy)));
        }
    }
}
