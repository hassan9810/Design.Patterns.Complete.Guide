namespace Design.Patterns.Complete.Guide.Structural
{
    public class StructuralPatterns
    {
        #region Adapter Pattern
        public static void DemonstrateAdapter()
        {
            Console.WriteLine("ADAPTER PATTERN - Payment System Integration");
            var legacySystem = new LegacyPaymentSystem();
            IModernPayment adapter = new PaymentAdapter(legacySystem);
            adapter.ProcessPayment(99.99m, "USD");
        }

        public class LegacyPaymentSystem
        {
            public void MakePayment(double amount) => Console.WriteLine($"Legacy: Processing ${amount}");
        }

        public interface IModernPayment { void ProcessPayment(decimal amount, string currency); }

        public class PaymentAdapter : IModernPayment
        {
            private readonly LegacyPaymentSystem _legacySystem;
            public PaymentAdapter(LegacyPaymentSystem legacySystem) => _legacySystem = legacySystem;

            public void ProcessPayment(decimal amount, string currency)
            {
                Console.WriteLine($"Adapter: Converting {amount} {currency}");
                _legacySystem.MakePayment((double)amount);
            }
        }
        #endregion

        #region Bridge Pattern
        public static void DemonstrateBridge()
        {
            Console.WriteLine("BRIDGE PATTERN - Device Control System");
            IDevice radio = new Radio();
            var remote = new RemoteControl(radio);
            remote.TogglePower();
            remote.VolumeUp();
        }

        public interface IDevice
        {
            bool IsEnabled(); void Enable(); void Disable();
            int GetVolume(); void SetVolume(int volume);
        }

        public class Radio : IDevice
        {
            private bool _on = false; private int _volume = 30;
            public bool IsEnabled() => _on;
            public void Enable() { _on = true; Console.WriteLine("Radio ON"); }
            public void Disable() { _on = false; Console.WriteLine("Radio OFF"); }
            public int GetVolume() => _volume;
            public void SetVolume(int volume) { _volume = volume; Console.WriteLine($"Volume: {volume}%"); }
        }

        public class RemoteControl
        {
            private IDevice device;
            public RemoteControl(IDevice device) => this.device = device;

            public void TogglePower()
            {
                if (device.IsEnabled()) device.Disable(); else device.Enable();
            }

            public void VolumeUp() => device.SetVolume(device.GetVolume() + 10);
        }
        #endregion

        #region Composite Pattern
        public static void DemonstrateComposite()
        {
            Console.WriteLine("COMPOSITE PATTERN - File System Hierarchy");
            var root = new Directory("Root");
            var docs = new Directory("Documents");
            docs.Add(new File("resume.pdf", 1024));
            root.Add(docs);
            root.Add(new File("readme.txt", 512));
            root.Display();
        }

        public abstract class FileSystemItem
        {
            protected string name;
            public FileSystemItem(string name) => this.name = name;
            public abstract long GetSize();
            public abstract void Display(int depth = 0);
        }

        public class File : FileSystemItem
        {
            private long size;
            public File(string name, long size) : base(name) => this.size = size;
            public override long GetSize() => size;
            public override void Display(int depth = 0) =>
                Console.WriteLine($"{new string(' ', depth * 2)}{name} ({size} bytes)");
        }

        public class Directory : FileSystemItem
        {
            private List<FileSystemItem> items = new List<FileSystemItem>();
            public Directory(string name) : base(name) { }
            public void Add(FileSystemItem item) => items.Add(item);
            public override long GetSize() => items.Sum(item => item.GetSize());

            public override void Display(int depth = 0)
            {
                Console.WriteLine($"{new string(' ', depth * 2)} {name}/");
                items.ForEach(item => item.Display(depth + 1));
            }
        }
        #endregion

        #region Decorator Pattern
        public static void DemonstrateDecorator()
        {
            Console.WriteLine("DECORATOR PATTERN - Coffee Shop System");
            ICoffee coffee = new SimpleCoffee();
            Console.WriteLine($"{coffee.GetDescription()} - ${coffee.GetCost()}");

            coffee = new MilkDecorator(coffee);
            Console.WriteLine($"{coffee.GetDescription()} - ${coffee.GetCost()}");
        }

        public interface ICoffee { double GetCost(); string GetDescription(); }

        public class SimpleCoffee : ICoffee
        {
            public double GetCost() => 2.0;
            public string GetDescription() => "Simple Coffee";
        }

        public abstract class CoffeeDecorator : ICoffee
        {
            protected ICoffee coffee;
            public CoffeeDecorator(ICoffee coffee) => this.coffee = coffee;
            public virtual double GetCost() => coffee.GetCost();
            public virtual string GetDescription() => coffee.GetDescription();
        }

        public class MilkDecorator : CoffeeDecorator
        {
            public MilkDecorator(ICoffee coffee) : base(coffee) { }
            public override double GetCost() => base.GetCost() + 0.5;
            public override string GetDescription() => base.GetDescription() + ", Milk";
        }
        #endregion

        #region Facade Pattern
        public static void DemonstrateFacade()
        {
            Console.WriteLine("FACADE PATTERN - Computer Startup System");
            var computer = new ComputerFacade();
            computer.StartComputer();
        }

        public class CPU { public void Execute() => Console.WriteLine("CPU: Executing"); }
        public class Memory { public void Load() => Console.WriteLine("Memory: Loading"); }
        public class HardDrive { public void Read() => Console.WriteLine("HDD: Reading"); }

        public class ComputerFacade
        {
            private CPU cpu = new CPU();
            private Memory memory = new Memory();
            private HardDrive hardDrive = new HardDrive();

            public void StartComputer()
            {
                Console.WriteLine("Starting computer...");
                hardDrive.Read();
                memory.Load();
                cpu.Execute();
                Console.WriteLine("Computer started!");
            }
        }
        #endregion

        #region Flyweight Pattern
        public static void DemonstrateFlyweight()
        {
            Console.WriteLine("FLYWEIGHT PATTERN - Character Optimization");
            var doc = new TextDocument();
            "Hello".ToCharArray().ToList().ForEach((c, i) => doc.AddCharacter(c, 0, i));
            doc.Display();
        }

        public class Character
        {
            private char symbol;
            public Character(char symbol) => this.symbol = symbol;
            public void Display(int x, int y) => Console.WriteLine($"'{symbol}' at ({x},{y})");
        }

        public static class CharacterFactory
        {
            private static Dictionary<char, Character> characters = new Dictionary<char, Character>();

            public static Character GetCharacter(char symbol)
            {
                if (!characters.ContainsKey(symbol))
                    characters[symbol] = new Character(symbol);
                return characters[symbol];
            }

            public static int GetCount() => characters.Count;
        }

        public class TextDocument
        {
            private List<(Character character, int x, int y)> characters = new List<(Character, int, int)>();

            public void AddCharacter(char symbol, int x, int y)
            {
                var character = CharacterFactory.GetCharacter(symbol);
                characters.Add((character, x, y));
            }

            public void Display()
            {
                characters.ForEach(c => c.character.Display(c.x, c.y));
                Console.WriteLine($"Total characters: {characters.Count}, Flyweights: {CharacterFactory.GetCount()}");
            }
        }
        #endregion

        #region Proxy Pattern
        public static void DemonstrateProxy()
        {
            Console.WriteLine("PROXY PATTERN - Image Loading System");
            IImage image = new ImageProxy("photo.jpg");
            Console.WriteLine("Image proxy created (no loading yet)");
            image.Display(); // Now it loads
            image.Display(); // Uses cached version
        }

        public interface IImage { void Display(); }

        public class RealImage : IImage
        {
            private string filename;

            public RealImage(string filename)
            {
                this.filename = filename;
                Console.WriteLine($"Loading {filename} from disk...");
            }

            public void Display() => Console.WriteLine($"Displaying {filename}");
        }

        public class ImageProxy : IImage
        {
            private string filename;
            private RealImage realImage;

            public ImageProxy(string filename) => this.filename = filename;

            public void Display()
            {
                if (realImage == null)
                    realImage = new RealImage(filename);
                realImage.Display();
            }
        }
        #endregion
    }

    // Extension method for demonstration
    public static class Extensions
    {
        public static void ForEach<T>(this IEnumerable<T> source, Action<T, int> action)
        {
            int index = 0;
            foreach (var item in source)
                action(item, index++);
        }
    }
}