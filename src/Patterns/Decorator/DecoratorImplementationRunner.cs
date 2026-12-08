namespace DesignPatterns.Patterns.DecoratorPattern
{

    abstract class Beverage
    {
        protected string _description = "Unknown Beverage";
        public virtual string GetDescription()
        {
            return _description;
        }
        public abstract double GetCost();
    }

    abstract class BeverageAddons : Beverage
    {
        protected Beverage beverage;

        protected BeverageAddons(Beverage beverage)
        {
            this.beverage = beverage;
        }
        public abstract override string GetDescription();
    }

    class Espresso : Beverage
    {
        public Espresso()
        {
            _description = "Espresso";
        }

        public override double GetCost()
        {
            return 0.20;
        }
    }

    class WhippedCream : BeverageAddons
    {
        public WhippedCream(Beverage beverage) : base(beverage)
        {
        }

        public override string GetDescription()
        {
            return beverage.GetDescription() + ", WhippedCream";
        }

        public override double GetCost()
        {
            return Math.Round(beverage.GetCost() + 0.10, 2);
        }
    }


    public class DecoratorImplementationRunner : IImplementationRunner
    {
        public void Run()
        {
            Beverage espresso = new Espresso();
            Console.WriteLine(espresso.GetDescription());
            Console.WriteLine(espresso.GetCost());

            Beverage cream = new WhippedCream(espresso);

            Console.WriteLine(cream.GetCost());
            Console.WriteLine(cream.GetDescription());
        }
    }
}

