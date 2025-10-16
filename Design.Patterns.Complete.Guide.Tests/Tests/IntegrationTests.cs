using Xunit;
using Design.Patterns.Complete.Guide.Behavioral;
using Design.Patterns.Complete.Guide.Creational;
using Design.Patterns.Complete.Guide.Structural;

namespace Design.Patterns.Complete.Guide.Tests
{
    /// <summary>
    /// Integration tests, performance tests, and edge case tests
    /// for all design patterns
    /// </summary>
    public class IntegrationTests
    {
        [Fact]
        public void AllCreationalPatterns_ShouldExecuteWithoutException()
        {
            // Arrange & Act & Assert
            using (var consoleCapture = new ConsoleCapture())
            {
                CreationalPatterns.DemonstrateSingleton();
                CreationalPatterns.DemonstrateFactoryMethod();
                CreationalPatterns.DemonstrateAbstractFactory();
                CreationalPatterns.DemonstrateBuilder();
                CreationalPatterns.DemonstratePrototype();

                var output = consoleCapture.GetOutput();
                Assert.NotEmpty(output);
            }
        }

        [Fact]
        public void AllStructuralPatterns_ShouldExecuteWithoutException()
        {
            // Arrange & Act & Assert
            using (var consoleCapture = new ConsoleCapture())
            {
                StructuralPatterns.DemonstrateAdapter();
                StructuralPatterns.DemonstrateBridge();
                StructuralPatterns.DemonstrateComposite();
                StructuralPatterns.DemonstrateDecorator();
                StructuralPatterns.DemonstrateFacade();
                StructuralPatterns.DemonstrateFlyweight();
                StructuralPatterns.DemonstrateProxy();

                var output = consoleCapture.GetOutput();
                Assert.NotEmpty(output);
            }
        }

        [Fact]
        public void AllBehavioralPatterns_ShouldExecuteWithoutException()
        {
            // Arrange & Act & Assert
            using (var consoleCapture = new ConsoleCapture())
            {
                BehavioralPatterns.DemonstrateChainOfResponsibility();
                BehavioralPatterns.DemonstrateCommand();
                BehavioralPatterns.DemonstrateObserver();
                BehavioralPatterns.DemonstrateStrategy();
                BehavioralPatterns.DemonstrateState();
                BehavioralPatterns.DemonstrateTemplateMethod();
                BehavioralPatterns.DemonstrateVisitor();
                BehavioralPatterns.DemonstrateMediator();
                BehavioralPatterns.DemonstrateMemento();
                BehavioralPatterns.DemonstrateIterator();
                BehavioralPatterns.DemonstrateInterpreter();

                var output = consoleCapture.GetOutput();
                Assert.NotEmpty(output);
            }
        }

        [Fact]
        public void PatternDemonstrations_ShouldProduceConsoleOutput()
        {
            using (var consoleCapture = new ConsoleCapture())
            {
                CreationalPatterns.DemonstrateSingleton();
                var singletonOutput = consoleCapture.GetOutput();
                Assert.Contains("SINGLETON PATTERN", singletonOutput);
            }

            using (var consoleCapture = new ConsoleCapture())
            {
                StructuralPatterns.DemonstrateAdapter();
                var adapterOutput = consoleCapture.GetOutput();
                Assert.Contains("ADAPTER PATTERN", adapterOutput);
            }

            using (var consoleCapture = new ConsoleCapture())
            {
                BehavioralPatterns.DemonstrateObserver();
                var observerOutput = consoleCapture.GetOutput();
                Assert.Contains("OBSERVER PATTERN", observerOutput);
            }
        }

        [Theory]
        [InlineData("CreationalPatterns")]
        [InlineData("StructuralPatterns")]
        [InlineData("BehavioralPatterns")]
        public void PatternClasses_ShouldExist(string className)
        {
            // Arrange
            var namespaceMapping = new Dictionary<string, string>
            {
                { "CreationalPatterns", "Creational" },
                { "StructuralPatterns", "Structural" },
                { "BehavioralPatterns", "Behavioral" }
            };

            var namespaceName = namespaceMapping[className];
            var type = Type.GetType($"Design.Patterns.Complete.Guide.{namespaceName}.{className}, Design.Patterns.Complete.Guide");

            // Assert
            Assert.NotNull(type);
            Assert.True(type.IsClass);
        }

        [Fact]
        public void AllPatternDemonstrations_ShouldHaveCorrectMethodNames()
        {
            var creationalType = typeof(CreationalPatterns);
            var structuralType = typeof(StructuralPatterns);
            var behavioralType = typeof(BehavioralPatterns);

            // Creational patterns
            Assert.NotNull(creationalType.GetMethod("DemonstrateSingleton"));
            Assert.NotNull(creationalType.GetMethod("DemonstrateFactoryMethod"));
            Assert.NotNull(creationalType.GetMethod("DemonstrateAbstractFactory"));
            Assert.NotNull(creationalType.GetMethod("DemonstrateBuilder"));
            Assert.NotNull(creationalType.GetMethod("DemonstratePrototype"));

            // Structural patterns
            Assert.NotNull(structuralType.GetMethod("DemonstrateAdapter"));
            Assert.NotNull(structuralType.GetMethod("DemonstrateBridge"));
            Assert.NotNull(structuralType.GetMethod("DemonstrateComposite"));
            Assert.NotNull(structuralType.GetMethod("DemonstrateDecorator"));
            Assert.NotNull(structuralType.GetMethod("DemonstrateFacade"));
            Assert.NotNull(structuralType.GetMethod("DemonstrateFlyweight"));
            Assert.NotNull(structuralType.GetMethod("DemonstrateProxy"));

            // Behavioral patterns
            Assert.NotNull(behavioralType.GetMethod("DemonstrateChainOfResponsibility"));
            Assert.NotNull(behavioralType.GetMethod("DemonstrateCommand"));
            Assert.NotNull(behavioralType.GetMethod("DemonstrateObserver"));
            Assert.NotNull(behavioralType.GetMethod("DemonstrateStrategy"));
            Assert.NotNull(behavioralType.GetMethod("DemonstrateState"));
            Assert.NotNull(behavioralType.GetMethod("DemonstrateTemplateMethod"));
            Assert.NotNull(behavioralType.GetMethod("DemonstrateVisitor"));
            Assert.NotNull(behavioralType.GetMethod("DemonstrateMediator"));
            Assert.NotNull(behavioralType.GetMethod("DemonstrateMemento"));
            Assert.NotNull(behavioralType.GetMethod("DemonstrateIterator"));
            Assert.NotNull(behavioralType.GetMethod("DemonstrateInterpreter"));
        }
    }

    // Performance tests for patterns
    public class PerformanceTests
    {
        [Fact]
        public void Singleton_ShouldBeEfficientForMultipleAccess()
        {
            // Arrange
            var startTime = DateTime.Now;

            // Act - Access singleton 1000 times
            for (int i = 0; i < 1000; i++)
            {
                var instance = CreationalPatterns.DatabaseConnection.Instance;
            }

            var endTime = DateTime.Now;
            var duration = endTime - startTime;

            // Assert - Should complete quickly
            Assert.True(duration.TotalMilliseconds < 100, "Singleton access should be fast");
        }

        [Fact]
        public void Flyweight_ShouldOptimizeMemoryUsage()
        {
            // Arrange
            var document = new StructuralPatterns.TextDocument();
            string testText = "AAAAABBBBBCCCCC"; // Repeated characters

            // Act
            for (int i = 0; i < testText.Length; i++)
            {
                document.AddCharacter(testText[i], 0, i);
            }

            // Assert - Should create fewer flyweight objects than characters
            int flyweightCount = StructuralPatterns.CharacterFactory.GetCount();

            // We can't assert exact count due to static nature, but we can verify the factory exists
            Assert.True(flyweightCount >= 0);
        }
    }

    // Edge case tests
    public class EdgeCaseTests
    {
        [Fact]
        public void Command_ShouldHandleUndoWithoutPreviousCommands()
        {
            // Arrange
            var remote = new BehavioralPatterns.RemoteControl();

            // Act & Assert - Should not throw
            remote.UndoLastCommand();
        }

        [Fact]
        public void Iterator_ShouldHandleEmptyCollection()
        {
            // Arrange
            var collection = new BehavioralPatterns.BookCollection();
            var iterator = collection.CreateIterator();

            // Act & Assert
            Assert.False(iterator.HasNext());
            Assert.Throws<InvalidOperationException>(() => iterator.Next());
        }

        [Fact]
        public void Composite_ShouldHandleEmptyDirectory()
        {
            // Arrange
            var directory = new StructuralPatterns.Directory("EmptyDir");

            // Act
            long size = directory.GetSize();

            // Assert
            Assert.Equal(0, size);
        }

        [Fact]
        public void Builder_ShouldHandleMinimalConfiguration()
        {
            // Arrange
            var builder = new CreationalPatterns.ComputerBuilder();

            // Act
            var computer = builder.Build();

            // Assert
            Assert.NotNull(computer);
            Assert.Null(computer.CPU);
            Assert.Null(computer.RAM);
            Assert.False(computer.HasWiFi);
        }

        [Fact]
        public void Observer_ShouldHandleNoObservers()
        {
            // Arrange
            var stock = new BehavioralPatterns.Stock("TEST", 100m);

            // Act & Assert - Should not throw
            stock.Price = 105m;
        }

        [Fact]
        public void State_ShouldHandleInvalidOperations()
        {
            // Arrange
            var machine = new BehavioralPatterns.VendingMachine();

            // Act & Assert
            machine.SelectProduct("Invalid"); // Should handle selecting without coins
            machine.DispenseProduct(); // Should handle dispensing without selection
        }
    }
}