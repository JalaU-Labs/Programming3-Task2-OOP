namespace Programming3.Task2.App.Models
{
    public class RubberBall : Ball
    {
        public RubberBall(string color, double volume, int hardness, double weight)
            : base(color, volume, hardness, weight)
        {
        }

        public override void Bounce()
        {
            Console.WriteLine("The rubber ball bounces higher due to its elasticity.");
        }
    }
}