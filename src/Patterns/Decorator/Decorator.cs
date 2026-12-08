using DesignPatterns.App;
using DesignPatterns.Patterns.DecoratorPattern;
using DesignPatterns.Utility;
using DesignPatterns.Views;

namespace DesignPatterns.Patterns
{
    public class Decorator(Application app) : ViewBase(app)
    {
        private string _patternName = "Decorator";

        public override void Render()
        {
            Intro();
            Back();
        }

        private void Intro()
        {


            Console.WriteLine($"=== {_patternName} Pattern ===");
            Console.WriteLine();
            Console.WriteLine($"The {_patternName} pattern attaches additional responsibilities to an object dynamically. Decorators provide a flexible alternative to subclassing for extending functionality.");


            DisplayUtilities.Divider();

            DecoratorImplementationRunner _runner = new DecoratorImplementationRunner();
            _runner.Run();

            DisplayUtilities.Divider();

            DisplayUtilities.PrintPatternName(_patternName);
        }
    }
}