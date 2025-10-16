using Xunit;
using static Design.Patterns.Complete.Guide.Creational.CreationalPatterns;

namespace Design.Patterns.Complete.Guide.Tests
{
    /// <summary>
    /// Unit tests for all 5 Creational Design Patterns
    /// Tests: Singleton, Factory Method, Abstract Factory, Builder, Prototype
    /// </summary>
    public class CreationalPatternsTests
    {
        #region Singleton Pattern Unit Tests (4 tests)

        [Fact]
        public void Singleton_ShouldReturnSameInstance()
        {
            // Arrange & Act
            var instance1 = DatabaseConnection.Instance;
            var instance2 = DatabaseConnection.Instance;

            // Assert
            Assert.NotNull(instance1);
            Assert.NotNull(instance2);
            Assert.Same(instance1, instance2);
        }

        [Fact]
        public async Task Singleton_ShouldBeThreadSafe()
        {
            // Arrange
            DatabaseConnection? instance1 = null;
            DatabaseConnection? instance2 = null;

            // Act
            var task1 = Task.Run(() => instance1 = DatabaseConnection.Instance);
            var task2 = Task.Run(() => instance2 = DatabaseConnection.Instance);

            await Task.WhenAll(task1, task2);

            // Assert
            Assert.Same(instance1, instance2);
        }

        [Fact]
        public void Singleton_ShouldHaveConnectionString()
        {
            // Arrange & Act
            var instance = DatabaseConnection.Instance;

            // Assert
            Assert.NotNull(instance.ConnectionString);
            Assert.Contains("Server=localhost", instance.ConnectionString);
        }

        [Fact]
        public void Singleton_ShouldExecuteQueries()
        {
            // Arrange
            var instance = DatabaseConnection.Instance;

            // Act & Assert - Should not throw exception
            instance.ExecuteQuery("SELECT * FROM TestTable");
        }

        #endregion

        #region Factory Method Pattern Unit Tests (3 tests)

        [Fact]
        public void CarFactory_ShouldCreateCarVehicle()
        {
            // Arrange
            VehicleFactory factory = new CarFactory();

            // Act
            Vehicle vehicle = factory.CreateVehicle();

            // Assert
            Assert.NotNull(vehicle);
            Assert.IsType<Car>(vehicle);
        }

        [Fact]
        public void MotorcycleFactory_ShouldCreateMotorcycleVehicle()
        {
            // Arrange
            VehicleFactory factory = new MotorcycleFactory();

            // Act
            Vehicle vehicle = factory.CreateVehicle();

            // Assert
            Assert.NotNull(vehicle);
            Assert.IsType<Motorcycle>(vehicle);
        }

        [Fact]
        public void Vehicle_ShouldHaveStartAndStopMethods()
        {
            // Arrange
            VehicleFactory carFactory = new CarFactory();
            VehicleFactory motorcycleFactory = new MotorcycleFactory();

            // Act
            Vehicle car = carFactory.CreateVehicle();
            Vehicle motorcycle = motorcycleFactory.CreateVehicle();

            // Assert & Act - These should not throw exceptions
            Assert.NotNull(car);
            Assert.NotNull(motorcycle);
            car.Start();
            car.Stop();
            motorcycle.Start();
            motorcycle.Stop();
        }

        #endregion

        #region Abstract Factory Pattern Unit Tests (3 tests)

        [Fact]
        public void WindowsUIFactory_ShouldCreateWindowsComponents()
        {
            // Arrange
            IUIFactory factory = new WindowsUIFactory();

            // Act
            IButton button = factory.CreateButton();
            ITextBox textBox = factory.CreateTextBox();

            // Assert
            Assert.NotNull(button);
            Assert.NotNull(textBox);
            Assert.IsType<WindowsButton>(button);
            Assert.IsType<WindowsTextBox>(textBox);
        }

        [Fact]
        public void MacUIFactory_ShouldCreateMacComponents()
        {
            // Arrange
            IUIFactory factory = new MacUIFactory();

            // Act
            IButton button = factory.CreateButton();
            ITextBox textBox = factory.CreateTextBox();

            // Assert
            Assert.NotNull(button);
            Assert.NotNull(textBox);
            Assert.IsType<MacButton>(button);
            Assert.IsType<MacTextBox>(textBox);
        }

        [Fact]
        public void UIComponents_ShouldRenderWithoutException()
        {
            // Arrange
            IUIFactory windowsFactory = new WindowsUIFactory();
            IUIFactory macFactory = new MacUIFactory();

            // Act & Assert - Should not throw exceptions
            var windowsButton = windowsFactory.CreateButton();
            var macButton = macFactory.CreateButton();

            windowsButton.Render();
            macButton.Render();
        }

        #endregion

        #region Builder Pattern Unit Tests (4 tests)

        [Fact]
        public void ComputerBuilder_ShouldCreateComputerWithAllComponents()
        {
            // Arrange
            var builder = new ComputerBuilder();

            // Act
            Computer computer = builder
                .SetCPU("Intel i7")
                .SetRAM("16GB")
                .SetStorage("1TB SSD")
                .SetGPU("NVIDIA RTX 3080")
                .AddWiFi()
                .AddBluetooth()
                .Build();

            // Assert
            Assert.NotNull(computer);
            Assert.Equal("Intel i7", computer.CPU);
            Assert.Equal("16GB", computer.RAM);
            Assert.Equal("1TB SSD", computer.Storage);
            Assert.Equal("NVIDIA RTX 3080", computer.GPU);
            Assert.True(computer.HasWiFi);
            Assert.True(computer.HasBluetooth);
        }

        [Fact]
        public void ComputerBuilder_ShouldCreateMinimalComputer()
        {
            // Arrange
            var builder = new ComputerBuilder();

            // Act
            Computer computer = builder
                .SetCPU("Intel i5")
                .SetRAM("8GB")
                .Build();

            // Assert
            Assert.NotNull(computer);
            Assert.Equal("Intel i5", computer.CPU);
            Assert.Equal("8GB", computer.RAM);
            Assert.Null(computer.Storage);
            Assert.Null(computer.GPU);
            Assert.False(computer.HasWiFi);
            Assert.False(computer.HasBluetooth);
        }

        [Fact]
        public void ComputerBuilder_ShouldSupportFluentInterface()
        {
            // Arrange
            var builder = new ComputerBuilder();

            // Act & Assert - Should be able to chain method calls
            var result = builder
                .SetCPU("Test CPU")
                .SetRAM("Test RAM")
                .AddWiFi();

            Assert.IsType<ComputerBuilder>(result);
        }

        [Fact]
        public void Computer_ToStringShouldContainAllComponents()
        {
            // Arrange
            var computer = new ComputerBuilder()
                .SetCPU("Intel i9")
                .SetRAM("32GB")
                .AddWiFi()
                .Build();

            // Act
            string result = computer.ToString();

            // Assert
            Assert.Contains("Intel i9", result);
            Assert.Contains("32GB", result);
            Assert.Contains("WiFi: Yes", result);
        }

        #endregion

        #region Prototype Pattern Unit Tests (4 tests)

        [Fact]
        public void Circle_CloneShouldCreateNewInstanceWithSameProperties()
        {
            // Arrange
            var original = new Circle
            {
                Color = "Red",
                X = 10,
                Y = 20,
                Radius = 15
            };

            // Act
            var cloned = (Circle)original.Clone();

            // Assert
            Assert.NotNull(cloned);
            Assert.NotSame(original, cloned); // Different instances
            Assert.Equal(original.Color, cloned.Color);
            Assert.Equal(original.X, cloned.X);
            Assert.Equal(original.Y, cloned.Y);
            Assert.Equal(original.Radius, cloned.Radius);
        }

        [Fact]
        public void Rectangle_CloneShouldCreateNewInstanceWithSameProperties()
        {
            // Arrange
            var original = new Rectangle
            {
                Color = "Blue",
                X = 5,
                Y = 10,
                Width = 20,
                Height = 30
            };

            // Act
            var cloned = (Rectangle)original.Clone();

            // Assert
            Assert.NotNull(cloned);
            Assert.NotSame(original, cloned); // Different instances
            Assert.Equal(original.Color, cloned.Color);
            Assert.Equal(original.X, cloned.X);
            Assert.Equal(original.Y, cloned.Y);
            Assert.Equal(original.Width, cloned.Width);
            Assert.Equal(original.Height, cloned.Height);
        }

        [Fact]
        public void ClonedShape_ShouldBeIndependentOfOriginal()
        {
            // Arrange
            var original = new Circle
            {
                Color = "Red",
                X = 10,
                Y = 20,
                Radius = 15
            };

            // Act
            var cloned = (Circle)original.Clone();
            cloned.Color = "Blue";
            cloned.X = 100;
            cloned.Radius = 25;

            // Assert
            Assert.Equal("Red", original.Color);
            Assert.Equal(10, original.X);
            Assert.Equal(15, original.Radius);

            Assert.Equal("Blue", cloned.Color);
            Assert.Equal(100, cloned.X);
            Assert.Equal(25, cloned.Radius);
        }

        [Fact]
        public void Shape_DrawShouldNotThrowException()
        {
            // Arrange
            var circle = new Circle { Color = "Red", X = 0, Y = 0, Radius = 10 };
            var rectangle = new Rectangle { Color = "Blue", X = 0, Y = 0, Width = 20, Height = 15 };

            // Act & Assert - Should not throw exceptions
            circle.Draw();
            rectangle.Draw();
        }

        #endregion
    }
}