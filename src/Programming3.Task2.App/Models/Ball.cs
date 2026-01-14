using Programming3.Task2.App.Interfaces;

namespace Programming3.Task2.App.Models
{
    public class Ball : IBall
    {
        public string Color { get; private set; }
        public double Volume { get; private set; }
        public int Hardness { get; private set; }
        public double Weight { get; private set; }

        public Ball(string color, double volume, int hardness, double weight)
        {
            Color = color;
            Volume = volume;
            Hardness = hardness;
            Weight = weight;
        }

        public virtual void Roll()
        {
            Console.WriteLine("The ball is rolling on the ground.");
        }

        public virtual void Bounce()
        {
            Console.WriteLine("The ball is bouncing normally.");
        }
    }
}