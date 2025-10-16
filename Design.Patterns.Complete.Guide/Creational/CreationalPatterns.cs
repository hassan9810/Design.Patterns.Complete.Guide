namespace Design.Patterns.Complete.Guide.Creational
{
    public class CreationalPatterns
    {
        #region Singleton Pattern
        public static void DemonstrateSingleton()
        {
            Console.WriteLine("SINGLETON PATTERN DEMONSTRATION");
            Console.WriteLine("Ensures a class has only one instance and provides global access to it");
            Console.WriteLine("Example: Database Connection Manager\n");

            var db1 = DatabaseConnection.Instance;
            var db2 = DatabaseConnection.Instance;

            Console.WriteLine($"Same instance: {ReferenceEquals(db1, db2)}");
            db1.ExecuteQuery("SELECT * FROM Users");
            db2.ExecuteQuery("SELECT * FROM Products");
        }

        // Singleton implementation
        public sealed class DatabaseConnection
        {
            private static DatabaseConnection _instance;
            private static readonly object _lockObject = new object();

            private DatabaseConnection()
            {
                ConnectionString = "Server=localhost;Database=MyDB;";
                Console.WriteLine("DatabaseConnection instance created");
            }

            public static DatabaseConnection Instance
            {
                get
                {
                    if (_instance == null)
                    {
                        lock (_lockObject)
                        {
                            if (_instance == null)
                                _instance = new DatabaseConnection();
                        }
                    }
                    return _instance;
                }
            }

            public string ConnectionString { get; private set; }

            public void ExecuteQuery(string query)
            {
                Console.WriteLine($"Executing: {query} on {ConnectionString}");
            }
        }
        #endregion

        #region Factory Method Pattern
        public static void DemonstrateFactoryMethod()
        {
            Console.WriteLine("FACTORY METHOD PATTERN DEMONSTRATION");
            Console.WriteLine("Creates objects without specifying exact classes, delegating creation to subclasses");
            Console.WriteLine("Example: Vehicle Manufacturing System\n");

            VehicleFactory carFactory = new CarFactory();
            Vehicle car = carFactory.CreateVehicle();
            car.Start();
            car.Stop();

            Console.WriteLine();

            VehicleFactory motorcycleFactory = new MotorcycleFactory();
            Vehicle motorcycle = motorcycleFactory.CreateVehicle();
            motorcycle.Start();
            motorcycle.Stop();
        }

        // Factory Method implementation
        public abstract class Vehicle
        {
            public abstract void Start();
            public abstract void Stop();
        }

        public class Car : Vehicle
        {
            public override void Start() => Console.WriteLine("Car engine started with a smooth purr");
            public override void Stop() => Console.WriteLine("Car engine stopped gracefully");
        }

        public class Motorcycle : Vehicle
        {
            public override void Start() => Console.WriteLine("Motorcycle engine roared to life");
            public override void Stop() => Console.WriteLine("Motorcycle engine stopped with a rumble");
        }

        public abstract class VehicleFactory
        {
            public abstract Vehicle CreateVehicle();
        }

        public class CarFactory : VehicleFactory
        {
            public override Vehicle CreateVehicle()
            {
                Console.WriteLine("CarFactory: Creating a new car...");
                return new Car();
            }
        }

        public class MotorcycleFactory : VehicleFactory
        {
            public override Vehicle CreateVehicle()
            {
                Console.WriteLine("MotorcycleFactory: Creating a new motorcycle...");
                return new Motorcycle();
            }
        }
        #endregion

        #region Abstract Factory Pattern
        public static void DemonstrateAbstractFactory()
        {
            Console.WriteLine("ABSTRACT FACTORY PATTERN DEMONSTRATION");
            Console.WriteLine("Creates families of related objects without specifying their concrete classes");
            Console.WriteLine("Example: Cross-platform UI Components\n");

            // Windows UI
            Console.WriteLine("Creating Windows UI:");
            IUIFactory windowsFactory = new WindowsUIFactory();
            IButton windowsButton = windowsFactory.CreateButton();
            ITextBox windowsTextBox = windowsFactory.CreateTextBox();
            windowsButton.Render();
            windowsTextBox.Render();

            Console.WriteLine();

            // Mac UI
            Console.WriteLine("Creating Mac UI:");
            IUIFactory macFactory = new MacUIFactory();
            IButton macButton = macFactory.CreateButton();
            ITextBox macTextBox = macFactory.CreateTextBox();
            macButton.Render();
            macTextBox.Render();
        }

        // Abstract Factory implementation
        public interface IButton
        {
            void Render();
        }

        public interface ITextBox
        {
            void Render();
        }

        public class WindowsButton : IButton
        {
            public void Render() => Console.WriteLine("Rendering Windows-style button with blue theme");
        }

        public class WindowsTextBox : ITextBox
        {
            public void Render() => Console.WriteLine("Rendering Windows-style textbox with system font");
        }

        public class MacButton : IButton
        {
            public void Render() => Console.WriteLine("Rendering Mac-style button with rounded corners");
        }

        public class MacTextBox : ITextBox
        {
            public void Render() => Console.WriteLine("Rendering Mac-style textbox with Helvetica font");
        }

        public interface IUIFactory
        {
            IButton CreateButton();
            ITextBox CreateTextBox();
        }

        public class WindowsUIFactory : IUIFactory
        {
            public IButton CreateButton()
            {
                Console.WriteLine("WindowsUIFactory: Creating Windows button");
                return new WindowsButton();
            }

            public ITextBox CreateTextBox()
            {
                Console.WriteLine("WindowsUIFactory: Creating Windows textbox");
                return new WindowsTextBox();
            }
        }

        public class MacUIFactory : IUIFactory
        {
            public IButton CreateButton()
            {
                Console.WriteLine("MacUIFactory: Creating Mac button");
                return new MacButton();
            }

            public ITextBox CreateTextBox()
            {
                Console.WriteLine("MacUIFactory: Creating Mac textbox");
                return new MacTextBox();
            }
        }
        #endregion

        #region Builder Pattern
        public static void DemonstrateBuilder()
        {
            Console.WriteLine("BUILDER PATTERN DEMONSTRATION");
            Console.WriteLine("Constructs complex objects step by step using the same construction code");
            Console.WriteLine("Example: Computer Configuration Builder\n");

            Computer gamingPC = new ComputerBuilder()
                .SetCPU("Intel Core i9-13900K")
                .SetRAM("32GB DDR5")
                .SetStorage("2TB NVMe SSD")
                .SetGPU("NVIDIA RTX 4080")
                .AddWiFi()
                .AddBluetooth()
                .Build();

            Console.WriteLine("Gaming PC Configuration:");
            Console.WriteLine(gamingPC);

            Console.WriteLine();

            Computer officePC = new ComputerBuilder()
                .SetCPU("Intel Core i5-13400")
                .SetRAM("16GB DDR4")
                .SetStorage("500GB SSD")
                .AddWiFi()
                .Build();

            Console.WriteLine("Office PC Configuration:");
            Console.WriteLine(officePC);
        }

        // Builder implementation
        public class Computer
        {
            public string CPU { get; set; }
            public string RAM { get; set; }
            public string Storage { get; set; }
            public string GPU { get; set; }
            public bool HasWiFi { get; set; }
            public bool HasBluetooth { get; set; }

            public override string ToString()
            {
                var specs = new List<string>();
                if (!string.IsNullOrEmpty(CPU)) specs.Add($"CPU: {CPU}");
                if (!string.IsNullOrEmpty(RAM)) specs.Add($"RAM: {RAM}");
                if (!string.IsNullOrEmpty(Storage)) specs.Add($"Storage: {Storage}");
                if (!string.IsNullOrEmpty(GPU)) specs.Add($"GPU: {GPU}");
                if (HasWiFi) specs.Add("WiFi: Yes");
                if (HasBluetooth) specs.Add("Bluetooth: Yes");

                return string.Join(", ", specs);
            }
        }

        public class ComputerBuilder
        {
            private Computer _computer = new Computer();

            public ComputerBuilder SetCPU(string cpu)
            {
                _computer.CPU = cpu;
                Console.WriteLine($"Added CPU: {cpu}");
                return this;
            }

            public ComputerBuilder SetRAM(string ram)
            {
                _computer.RAM = ram;
                Console.WriteLine($"Added RAM: {ram}");
                return this;
            }

            public ComputerBuilder SetStorage(string storage)
            {
                _computer.Storage = storage;
                Console.WriteLine($"Added Storage: {storage}");
                return this;
            }

            public ComputerBuilder SetGPU(string gpu)
            {
                _computer.GPU = gpu;
                Console.WriteLine($"Added GPU: {gpu}");
                return this;
            }

            public ComputerBuilder AddWiFi()
            {
                _computer.HasWiFi = true;
                Console.WriteLine("Added WiFi capability");
                return this;
            }

            public ComputerBuilder AddBluetooth()
            {
                _computer.HasBluetooth = true;
                Console.WriteLine("Added Bluetooth capability");
                return this;
            }

            public Computer Build()
            {
                Console.WriteLine("Computer build completed!");
                return _computer;
            }
        }
        #endregion

        #region Prototype Pattern
        public static void DemonstratePrototype()
        {
            Console.WriteLine("PROTOTYPE PATTERN DEMONSTRATION");
            Console.WriteLine("Creates objects by cloning an existing instance rather than creating new ones");
            Console.WriteLine("Example: Shape Cloning System\n");

            // Create original shapes
            Circle originalCircle = new Circle
            {
                Color = "Red",
                X = 10,
                Y = 20,
                Radius = 15
            };

            Rectangle originalRectangle = new Rectangle
            {
                Color = "Blue",
                X = 5,
                Y = 10,
                Width = 20,
                Height = 30
            };

            Console.WriteLine("Original shapes:");
            originalCircle.Draw();
            originalRectangle.Draw();

            Console.WriteLine("\nCloning shapes and modifying:");

            // Clone and modify
            Circle clonedCircle = (Circle)originalCircle.Clone();
            clonedCircle.Color = "Green";
            clonedCircle.X = 50;
            clonedCircle.Radius = 25;

            Rectangle clonedRectangle = (Rectangle)originalRectangle.Clone();
            clonedRectangle.Color = "Yellow";
            clonedRectangle.Y = 40;
            clonedRectangle.Width = 15;

            Console.WriteLine("Cloned and modified shapes:");
            clonedCircle.Draw();
            clonedRectangle.Draw();
        }

        // Prototype implementation
        public abstract class Shape
        {
            public string Color { get; set; }
            public int X { get; set; }
            public int Y { get; set; }

            public abstract Shape Clone();
            public abstract void Draw();
        }

        public class Circle : Shape
        {
            public int Radius { get; set; }

            public override Shape Clone()
            {
                Console.WriteLine($"Cloning circle at ({X},{Y})");
                return new Circle
                {
                    Color = Color,
                    X = X,
                    Y = Y,
                    Radius = Radius
                };
            }

            public override void Draw()
            {
                Console.WriteLine($"Drawing {Color} Circle at ({X},{Y}) with radius {Radius}");
            }
        }

        public class Rectangle : Shape
        {
            public int Width { get; set; }
            public int Height { get; set; }

            public override Shape Clone()
            {
                Console.WriteLine($"Cloning rectangle at ({X},{Y})");
                return new Rectangle
                {
                    Color = Color,
                    X = X,
                    Y = Y,
                    Width = Width,
                    Height = Height
                };
            }

            public override void Draw()
            {
                Console.WriteLine($"Drawing {Color} Rectangle at ({X},{Y}) with size {Width}x{Height}");
            }
        }
        #endregion
    }
}