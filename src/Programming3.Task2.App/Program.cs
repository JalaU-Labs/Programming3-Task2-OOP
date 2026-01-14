using Programming3.Task2.App.Models;
using Programming3.Task2.App.DataStructures;

namespace Programming3.Task2.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ball normalBall = new Ball("Red", 3.2, 5, 0.45);
            Ball rubberBall = new RubberBall("Orange", 3.0, 7, 0.40);

            normalBall.Roll();
            normalBall.Bounce();

            rubberBall.Roll();
            rubberBall.Bounce();
            
            DataStructureExamples.ShowExamples();
        }
    }
}