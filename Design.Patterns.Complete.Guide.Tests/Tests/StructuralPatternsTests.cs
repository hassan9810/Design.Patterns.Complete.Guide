using Xunit;
using static Design.Patterns.Complete.Guide.Structural.StructuralPatterns;

namespace Design.Patterns.Complete.Guide.Tests
{
    /// <summary>
    /// Unit tests for all 7 Structural Design Patterns
    /// Tests: Adapter, Bridge, Composite, Decorator, Facade, Flyweight, Proxy
    /// </summary>
    public class StructuralPatternsTests
    {
        #region Adapter Pattern Unit Tests (3 tests)

        [Fact]
        public void PaymentAdapter_ShouldProcessPaymentThroughLegacySystem()
        {
            // Arrange
            var legacySystem = new LegacyPaymentSystem();
            var adapter = new PaymentAdapter(legacySystem);

            // Act & Assert - Should not throw exception
            adapter.ProcessPayment(100.50m, "USD");
        }

        [Fact]
        public void PaymentAdapter_ShouldAcceptDifferentCurrencies()
        {
            // Arrange
            var legacySystem = new LegacyPaymentSystem();
            var adapter = new PaymentAdapter(legacySystem);

            // Act & Assert - Should handle different currencies without exception
            adapter.ProcessPayment(100m, "USD");
            adapter.ProcessPayment(85m, "EUR");
            adapter.ProcessPayment(130m, "CAD");
        }

        [Fact]
        public void LegacyPaymentSystem_ShouldProcessPayment()
        {
            // Arrange
            var legacySystem = new LegacyPaymentSystem();

            // Act & Assert - Should not throw exception
            legacySystem.MakePayment(99.99);
        }

        #endregion

        #region Bridge Pattern Unit Tests (5 tests)

        [Fact]
        public void Radio_ShouldStartDisabled()
        {
            // Arrange & Act
            var radio = new Radio();

            // Assert
            Assert.False(radio.IsEnabled());
            Assert.Equal(30, radio.GetVolume()); // Default volume
        }

        [Fact]
        public void Radio_ShouldEnableAndDisable()
        {
            // Arrange
            var radio = new Radio();

            // Act
            radio.Enable();

            // Assert
            Assert.True(radio.IsEnabled());

            // Act
            radio.Disable();

            // Assert
            Assert.False(radio.IsEnabled());
        }

        [Fact]
        public void Radio_ShouldSetVolume()
        {
            // Arrange
            var radio = new Radio();

            // Act
            radio.SetVolume(75);

            // Assert
            Assert.Equal(75, radio.GetVolume());
        }

        [Fact]
        public void RemoteControl_ShouldTogglePower()
        {
            // Arrange
            var radio = new Radio();
            var remote = new RemoteControl(radio);

            // Act
            remote.TogglePower();

            // Assert
            Assert.True(radio.IsEnabled());

            // Act
            remote.TogglePower();

            // Assert
            Assert.False(radio.IsEnabled());
        }

        [Fact]
        public void RemoteControl_ShouldIncreaseVolume()
        {
            // Arrange
            var radio = new Radio();
            var remote = new RemoteControl(radio);
            int initialVolume = radio.GetVolume();

            // Act
            remote.VolumeUp();

            // Assert
            Assert.Equal(initialVolume + 10, radio.GetVolume());
        }

        #endregion

        #region Composite Pattern Unit Tests (4 tests)

        [Fact]
        public void File_ShouldReturnCorrectSize()
        {
            // Arrange
            var file = new Design.Patterns.Complete.Guide.Structural.StructuralPatterns.File("test.txt", 1024);

            // Act
            long size = file.GetSize();

            // Assert
            Assert.Equal(1024, size);
        }

        [Fact]
        public void Directory_ShouldCalculateTotalSize()
        {
            // Arrange
            var directory = new Design.Patterns.Complete.Guide.Structural.StructuralPatterns.Directory("TestDir");
            var file1 = new Design.Patterns.Complete.Guide.Structural.StructuralPatterns.File("file1.txt", 500);
            var file2 = new Design.Patterns.Complete.Guide.Structural.StructuralPatterns.File("file2.txt", 300);

            // Act
            directory.Add(file1);
            directory.Add(file2);

            // Assert
            Assert.Equal(800, directory.GetSize());
        }

        [Fact]
        public void Directory_ShouldSupportNestedDirectories()
        {
            // Arrange
            var root = new Design.Patterns.Complete.Guide.Structural.StructuralPatterns.Directory("Root");
            var subDir = new Design.Patterns.Complete.Guide.Structural.StructuralPatterns.Directory("SubDir");
            var file1 = new Design.Patterns.Complete.Guide.Structural.StructuralPatterns.File("root_file.txt", 100);
            var file2 = new Design.Patterns.Complete.Guide.Structural.StructuralPatterns.File("sub_file.txt", 200);

            // Act
            subDir.Add(file2);
            root.Add(file1);
            root.Add(subDir);

            // Assert
            Assert.Equal(300, root.GetSize());
        }

        [Fact]
        public void FileSystemItem_DisplayShouldNotThrowException()
        {
            // Arrange
            var file = new Design.Patterns.Complete.Guide.Structural.StructuralPatterns.File("test.txt", 100);
            var directory = new Design.Patterns.Complete.Guide.Structural.StructuralPatterns.Directory("TestDir");
            directory.Add(file);

            // Act & Assert - Should not throw exceptions
            file.Display();
            directory.Display();
        }

        #endregion

        #region Decorator Pattern Unit Tests (3 tests)

        [Fact]
        public void SimpleCoffee_ShouldHaveBaseCostAndDescription()
        {
            // Arrange
            var coffee = new SimpleCoffee();

            // Act & Assert
            Assert.Equal(2.0, coffee.GetCost());
            Assert.Equal("Simple Coffee", coffee.GetDescription());
        }

        [Fact]
        public void MilkDecorator_ShouldAddCostAndDescription()
        {
            // Arrange
            ICoffee coffee = new SimpleCoffee();
            coffee = new MilkDecorator(coffee);

            // Act & Assert
            Assert.Equal(2.5, coffee.GetCost()); // 2.0 + 0.5
            Assert.Equal("Simple Coffee, Milk", coffee.GetDescription());
        }

        [Fact]
        public void Decorator_ShouldSupportChaining()
        {
            // Arrange
            ICoffee coffee = new SimpleCoffee();
            coffee = new MilkDecorator(coffee);
            coffee = new MilkDecorator(coffee); // Double milk

            // Act & Assert
            Assert.Equal(3.0, coffee.GetCost()); // 2.0 + 0.5 + 0.5
            Assert.Equal("Simple Coffee, Milk, Milk", coffee.GetDescription());
        }

        #endregion

        #region Facade Pattern Unit Tests (4 tests)

        [Fact]
        public void CPU_ShouldExecuteWithoutException()
        {
            // Arrange
            var cpu = new CPU();

            // Act & Assert - Should not throw exception
            cpu.Execute();
        }

        [Fact]
        public void Memory_ShouldLoadWithoutException()
        {
            // Arrange
            var memory = new Memory();

            // Act & Assert - Should not throw exception
            memory.Load();
        }

        [Fact]
        public void HardDrive_ShouldReadWithoutException()
        {
            // Arrange
            var hardDrive = new HardDrive();

            // Act & Assert - Should not throw exception
            hardDrive.Read();
        }

        [Fact]
        public void ComputerFacade_ShouldStartComputerWithoutException()
        {
            // Arrange
            var computer = new ComputerFacade();

            // Act & Assert - Should not throw exception
            computer.StartComputer();
        }

        #endregion

        #region Flyweight Pattern Unit Tests (5 tests)

        [Fact]
        public void CharacterFactory_ShouldReturnSameInstanceForSameCharacter()
        {
            // Arrange & Act
            var char1 = CharacterFactory.GetCharacter('A');
            var char2 = CharacterFactory.GetCharacter('A');

            // Assert
            Assert.Same(char1, char2);
        }

        [Fact]
        public void CharacterFactory_ShouldReturnDifferentInstancesForDifferentCharacters()
        {
            // Arrange & Act
            var charA = CharacterFactory.GetCharacter('A');
            var charB = CharacterFactory.GetCharacter('B');

            // Assert
            Assert.NotSame(charA, charB);
        }

        [Fact]
        public void CharacterFactory_ShouldTrackCreatedCharacters()
        {
            // Arrange
            int initialCount = CharacterFactory.GetCount();

            // Act
            CharacterFactory.GetCharacter('X');
            CharacterFactory.GetCharacter('Y');
            CharacterFactory.GetCharacter('X'); // Should reuse existing

            // Assert
            Assert.Equal(initialCount + 2, CharacterFactory.GetCount()); // Only 2 new characters
        }

        [Fact]
        public void TextDocument_ShouldAddCharacters()
        {
            // Arrange
            var document = new TextDocument();

            // Act
            document.AddCharacter('H', 0, 0);
            document.AddCharacter('i', 0, 1);

            // Assert - Should not throw exception
            document.Display();
        }

        [Fact]
        public void Character_DisplayShouldNotThrowException()
        {
            // Arrange
            var character = new Character('A');

            // Act & Assert - Should not throw exception
            character.Display(0, 0);
        }

        #endregion

        #region Proxy Pattern Unit Tests (3 tests)

        [Fact]
        public void RealImage_ShouldDisplayWithoutException()
        {
            // Arrange
            var realImage = new RealImage("test.jpg");

            // Act & Assert - Should not throw exception
            realImage.Display();
        }

        [Fact]
        public void ImageProxy_ShouldCreateWithoutLoadingImage()
        {
            // Arrange & Act
            var proxy = new ImageProxy("large_image.jpg");

            // Assert - Should create successfully without loading
            Assert.NotNull(proxy);
        }

        [Fact]
        public void ImageProxy_ShouldLoadImageOnFirstDisplay()
        {
            // Arrange
            var proxy = new ImageProxy("test_image.jpg");

            // Act & Assert - Should not throw exception
            proxy.Display(); // First call loads the image
            proxy.Display(); // Second call uses loaded image
        }

        #endregion
    }

    // Test helper class for capturing console output
    public class ConsoleCapture : IDisposable
    {
        private readonly StringWriter stringWriter;
        private readonly TextWriter originalOutput;

        public ConsoleCapture()
        {
            stringWriter = new StringWriter();
            originalOutput = Console.Out;
            Console.SetOut(stringWriter);
        }

        public string GetOutput()
        {
            return stringWriter.ToString();
        }

        public void Dispose()
        {
            Console.SetOut(originalOutput);
            stringWriter.Dispose();
        }
    }
}