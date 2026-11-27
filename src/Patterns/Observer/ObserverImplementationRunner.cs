namespace DesignPatterns.Patterns.ObserverPattern
{
    interface IObserver
    {
        public void Update(IGameState subject, GameEvent gameEvent);
    }

    interface ISubject
    {
        public void AttachObserver(IObserver observer);
        public void DetachObserver(IObserver observer);
        public void Notify(GameEvent gameEvent);
    }

    interface IGameState
    {
        int Health { get; }
        int Score { get; }
        string DisplayMessage { get; }
    }

    public enum GameEvent
    {
        HealthChanged,
        ScoreChanged,
        MessageChanged
    }

    class GameData : ISubject, IGameState
    {
        private List<IObserver> _observers = new();
        private int _score = 0;
        private int _health = 100;
        private string _displayMessage = "";

        // read-only properties
        public int Score => _score;
        public int Health => _health;
        public string DisplayMessage => _displayMessage;


        public void AttachObserver(IObserver observer)
        {
            _observers.Add(observer);
            Console.WriteLine($"Attached {observer.GetType().Name} to {this.GetType().Name}");
        }

        public void DetachObserver(IObserver observer)
        {
            _observers.Remove(observer);
            Console.WriteLine($"Detached {observer.GetType().Name} from {this.GetType().Name}");
        }

        public void Notify(GameEvent gameEvent)
        {
            foreach (IObserver o in _observers)
            {
                o.Update(this, gameEvent);
            }
        }

        public void GetHit()
        {
            if (_health > 0)
            {
                _health -= 10;
            }
            else
            {
                _health = 0;
                UpdateDisplayMessage("Game Over");
            }

            this.Notify(GameEvent.HealthChanged);
        }

        public void Attack()
        {
            if (_health > 0)
            {
                _score += 10;
                this.Notify(GameEvent.ScoreChanged);
            }
            else
            {
                UpdateDisplayMessage("You're dead... Dead people can't attack!");
            }
        }

        public void UpdateDisplayMessage(string message)
        {
            _displayMessage = message;

            this.Notify(GameEvent.MessageChanged);
        }
    }


    class HealthDisplay() : IObserver
    {
        public void Update(IGameState subject, GameEvent gameEvent)
        {
            if (gameEvent == GameEvent.HealthChanged)
                Console.WriteLine($"Health: {subject.Health}");
        }
    }
    class ScoreDisplay() : IObserver
    {
        public void Update(IGameState subject, GameEvent gameEvent)
        {
            if (gameEvent == GameEvent.ScoreChanged)
                Console.WriteLine($"Score: {subject.Score}");
        }
    }
    class MessageDisplay() : IObserver
    {
        public void Update(IGameState subject, GameEvent gameEvent)
        {
            if (gameEvent == GameEvent.MessageChanged)
                Console.WriteLine(subject.DisplayMessage);
        }
    }

    public class ObserverImplementationRunner : IImplementationRunner
    {

        public void Run()
        {
            GameData gameData = new GameData();

            HealthDisplay hp = new HealthDisplay();
            ScoreDisplay sc = new ScoreDisplay();
            MessageDisplay mg = new MessageDisplay();

            gameData.AttachObserver(hp);
            gameData.AttachObserver(sc);
            gameData.AttachObserver(mg);


            gameData.Attack();

            for (int i = 0; i < 11; i++)
            {
                gameData.GetHit();
            }

            gameData.DetachObserver(sc);

            gameData.Attack();
        }
    }
}