namespace SantaWorkshop.Models
{
    public class Order
    {
        private ToyType _toy;
        private int _reward;

        public ToyType Toy
        {
            get { return _toy; }
            set { _toy = value; }
        }

        public int Reward
        {
            get { return _reward; }
            set { _reward = value; }
        }

        public Order(ToyType toy, int reward)
        {
            Toy = toy;
            Reward = reward;
        }
    }
}
