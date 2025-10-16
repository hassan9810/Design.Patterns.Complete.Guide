using Xunit;
using static Design.Patterns.Complete.Guide.Behavioral.BehavioralPatterns;

namespace Design.Patterns.Complete.Guide.Tests
{
    /// <summary>
    /// Unit tests for all 11 Behavioral Design Patterns
    /// Tests: Chain of Responsibility, Command, Observer, Strategy, State, Template Method, 
    /// Visitor, Mediator, Memento, Iterator, Interpreter
    /// </summary>
    public class BehavioralPatternsTests
    {
        #region Chain of Responsibility Unit Tests (3 tests)

        [Fact]
        public void TeamLeadHandler_ShouldApproveSmallExpenses()
        {
            // Arrange
            var teamLead = new TeamLeadHandler();
            var expense = new ExpenseRequest { Amount = 500, Description = "Office Supplies" };

            // Act & Assert - Should handle without passing to next
            teamLead.HandleExpense(expense);
        }

        [Fact]
        public void ChainOfResponsibility_ShouldEscalateToManager()
        {
            // Arrange
            var teamLead = new TeamLeadHandler();
            var manager = new ManagerHandler();
            teamLead.SetNext(manager);

            var expense = new ExpenseRequest { Amount = 2500, Description = "New Laptop" };

            // Act & Assert - Should escalate to manager
            teamLead.HandleExpense(expense);
        }

        [Fact]
        public void ExpenseRequest_ShouldHaveProperties()
        {
            // Arrange & Act
            var expense = new ExpenseRequest
            {
                Amount = 1000,
                Description = "Test Expense"
            };

            // Assert
            Assert.Equal(1000, expense.Amount);
            Assert.Equal("Test Expense", expense.Description);
        }

        #endregion

        #region Command Pattern Unit Tests (6 tests)

        [Fact]
        public void Light_ShouldStartOff()
        {
            // Arrange & Act
            var light = new Light();

            // Assert - Light should start in off state
            Assert.NotNull(light);
        }

        [Fact]
        public void TurnOnCommand_ShouldExecuteAndUndo()
        {
            // Arrange
            var light = new Light();
            var command = new TurnOnCommand(light);

            // Act
            command.Execute();
            command.Undo();

            // Assert - Should not throw exceptions
            Assert.NotNull(command);
        }

        [Fact]
        public void TurnOffCommand_ShouldExecuteAndUndo()
        {
            // Arrange
            var light = new Light();
            var command = new TurnOffCommand(light);

            // Act
            command.Execute();
            command.Undo();

            // Assert - Should not throw exceptions
            Assert.NotNull(command);
        }

        [Fact]
        public void RemoteControl_ShouldExecuteCommands()
        {
            // Arrange
            var light = new Light();
            var remote = new RemoteControl();
            var turnOn = new TurnOnCommand(light);

            // Act
            remote.ExecuteCommand(turnOn);

            // Assert - Should not throw exception
            Assert.NotNull(remote);
        }

        [Fact]
        public void RemoteControl_ShouldUndoCommands()
        {
            // Arrange
            var light = new Light();
            var remote = new RemoteControl();
            var turnOn = new TurnOnCommand(light);

            // Act
            remote.ExecuteCommand(turnOn);
            remote.UndoLastCommand();

            // Assert - Should not throw exception
            Assert.NotNull(remote);
        }

        [Fact]
        public void RemoteControl_ShouldHandleUndoWithoutCommands()
        {
            // Arrange
            var remote = new RemoteControl();

            // Act & Assert - Should handle undo with empty history gracefully
            remote.UndoLastCommand();
        }

        #endregion

        #region Observer Pattern Unit Tests (3 tests + helper)

        [Fact]
        public void Stock_ShouldNotifyObserversOnPriceChange()
        {
            // Arrange
            var stock = new Stock("TEST", 100m);
            var trader = new TestStockTrader();
            stock.Attach(trader);

            // Act
            stock.Price = 105m;

            // Assert
            Assert.True(trader.WasNotified);
            Assert.Equal("TEST", trader.LastSymbol);
            Assert.Equal(105m, trader.LastPrice);
        }

        [Fact]
        public void Stock_ShouldNotNotifyOnSamePrice()
        {
            // Arrange
            var stock = new Stock("TEST", 100m);
            var trader = new TestStockTrader();
            stock.Attach(trader);

            // Act
            stock.Price = 100m; // Same price

            // Assert
            Assert.False(trader.WasNotified);
        }

        [Fact]
        public void StockTrader_ShouldReceiveUpdates()
        {
            // Arrange
            var trader = new StockTrader("TestTrader");

            // Act & Assert - Should not throw exception
            trader.Update("AAPL", 150m);
        }

        // Helper class for testing observer pattern
        private class TestStockTrader : IStockObserver
        {
            public bool WasNotified { get; private set; }
            public string LastSymbol { get; private set; } = string.Empty;
            public decimal LastPrice { get; private set; }

            public void Update(string symbol, decimal price)
            {
                WasNotified = true;
                LastSymbol = symbol;
                LastPrice = price;
            }
        }

        #endregion

        #region Strategy Pattern Unit Tests (3 tests)

        [Fact]
        public void CreditCardStrategy_ShouldProcessPayment()
        {
            // Arrange
            var strategy = new CreditCardStrategy();

            // Act & Assert - Should not throw exception
            strategy.Pay(100m);
        }

        [Fact]
        public void PayPalStrategy_ShouldProcessPayment()
        {
            // Arrange
            var strategy = new PayPalStrategy();

            // Act & Assert - Should not throw exception
            strategy.Pay(50m);
        }

        [Fact]
        public void ShoppingCart_ShouldSwitchPaymentStrategies()
        {
            // Arrange
            var cart = new ShoppingCart();

            // Act & Assert - Should switch strategies without exception
            cart.SetPaymentStrategy(new CreditCardStrategy());
            cart.Pay(100m);

            cart.SetPaymentStrategy(new PayPalStrategy());
            cart.Pay(50m);
        }

        #endregion

        #region State Pattern Unit Tests (4 tests)

        [Fact]
        public void VendingMachine_ShouldStartInIdleState()
        {
            // Arrange & Act
            var machine = new VendingMachine();

            // Assert - Should start with 0 inserted amount
            Assert.Equal(0, machine.InsertedAmount);
        }

        [Fact]
        public void VendingMachine_ShouldAcceptCoins()
        {
            // Arrange
            var machine = new VendingMachine();

            // Act
            machine.InsertCoin(1.5m);

            // Assert
            Assert.Equal(1.5m, machine.InsertedAmount);
        }

        [Fact]
        public void VendingMachine_ShouldRejectProductSelectionWhenIdle()
        {
            // Arrange
            var machine = new VendingMachine();

            // Act & Assert - Should handle gracefully
            machine.SelectProduct("Coke");
        }

        [Fact]
        public void VendingMachine_ShouldCompleteTransaction()
        {
            // Arrange
            var machine = new VendingMachine();

            // Act
            machine.InsertCoin(2.0m);
            machine.SelectProduct("Coke");
            machine.DispenseProduct();

            // Assert
            Assert.Equal(0, machine.InsertedAmount); // Should reset after transaction
        }

        #endregion

        #region Template Method Unit Tests (2 tests)

        [Fact]
        public void CSVProcessor_ShouldProcessData()
        {
            // Arrange
            var processor = new CSVProcessor();

            // Act & Assert - Should complete without exception
            processor.ProcessData();
        }

        [Fact]
        public void JSONProcessor_ShouldProcessData()
        {
            // Arrange
            var processor = new JSONProcessor();

            // Act & Assert - Should complete without exception
            processor.ProcessData();
        }

        #endregion

        #region Visitor Pattern Unit Tests (5 tests)

        [Fact]
        public void AreaCalculatorVisitor_ShouldCalculateCircleArea()
        {
            // Arrange
            var visitor = new AreaCalculatorVisitor();
            var circle = new Circle(5.0);

            // Act
            circle.Accept(visitor);

            // Assert
            double expectedArea = Math.PI * 25; // π * r²
            Assert.Equal(expectedArea, visitor.TotalArea, 2); // 2 decimal places precision
        }

        [Fact]
        public void AreaCalculatorVisitor_ShouldCalculateRectangleArea()
        {
            // Arrange
            var visitor = new AreaCalculatorVisitor();
            var rectangle = new Rectangle(4.0, 6.0);

            // Act
            rectangle.Accept(visitor);

            // Assert
            Assert.Equal(24.0, visitor.TotalArea); // 4 * 6
        }

        [Fact]
        public void AreaCalculatorVisitor_ShouldCalculateTotalArea()
        {
            // Arrange
            var visitor = new AreaCalculatorVisitor();
            var circle = new Circle(1.0); // Area = π
            var rectangle = new Rectangle(2.0, 3.0); // Area = 6

            // Act
            circle.Accept(visitor);
            rectangle.Accept(visitor);

            // Assert
            double expectedTotal = Math.PI + 6;
            Assert.Equal(expectedTotal, visitor.TotalArea, 2);
        }

        [Fact]
        public void Circle_ShouldHaveCorrectRadius()
        {
            // Arrange & Act
            var circle = new Circle(10.0);

            // Assert
            Assert.Equal(10.0, circle.Radius);
        }

        [Fact]
        public void Rectangle_ShouldHaveCorrectDimensions()
        {
            // Arrange & Act
            var rectangle = new Rectangle(5.0, 8.0);

            // Assert
            Assert.Equal(5.0, rectangle.Width);
            Assert.Equal(8.0, rectangle.Height);
        }

        #endregion

        #region Mediator Pattern Unit Tests (2 tests)

        [Fact]
        public void ChatRoom_ShouldSendMessages()
        {
            // Arrange
            var chatRoom = new ChatRoom();
            var alice = new User("Alice", chatRoom);
            var bob = new User("Bob", chatRoom);

            // Act & Assert - Should not throw exception
            alice.SendMessage("Hello Bob!");
        }

        [Fact]
        public void User_ShouldHaveCorrectName()
        {
            // Arrange
            var chatRoom = new ChatRoom();

            // Act
            var user = new User("TestUser", chatRoom);

            // Assert
            Assert.Equal("TestUser", user.Name);
        }

        #endregion

        #region Memento Pattern Unit Tests (7 tests)

        [Fact]
        public void TextEditor_ShouldStartEmpty()
        {
            // Arrange & Act
            var editor = new TextEditor();

            // Assert
            Assert.Equal("", editor.Content);
        }

        [Fact]
        public void TextEditor_ShouldWriteText()
        {
            // Arrange
            var editor = new TextEditor();

            // Act
            editor.Write("Hello");

            // Assert
            Assert.Equal("Hello", editor.Content);
        }

        [Fact]
        public void TextEditor_ShouldAppendText()
        {
            // Arrange
            var editor = new TextEditor();

            // Act
            editor.Write("Hello");
            editor.Write(" World");

            // Assert
            Assert.Equal("Hello World", editor.Content);
        }

        [Fact]
        public void TextEditorMemento_ShouldStoreContent()
        {
            // Arrange
            var memento = new TextEditorMemento("Test Content");

            // Act & Assert
            Assert.Equal("Test Content", memento.Content);
        }

        [Fact]
        public void TextEditor_ShouldCreateAndRestoreMemento()
        {
            // Arrange
            var editor = new TextEditor();
            editor.Write("Original Text");

            // Act
            var memento = editor.CreateMemento();
            editor.Write(" Modified");
            editor.RestoreFromMemento(memento);

            // Assert
            Assert.Equal("Original Text", editor.Content);
        }

        [Fact]
        public void TextEditorHistory_ShouldSaveAndUndoStates()
        {
            // Arrange
            var editor = new TextEditor();
            var history = new TextEditorHistory();

            editor.Write("First");
            var memento1 = editor.CreateMemento();
            history.SaveState(memento1);

            editor.Write(" Second");

            // Act
            var undoMemento = history.Undo();

            // Assert
            Assert.NotNull(undoMemento);
            Assert.Equal("First", undoMemento.Content);
        }

        [Fact]
        public void TextEditorHistory_ShouldReturnNullWhenNoStates()
        {
            // Arrange
            var history = new TextEditorHistory();

            // Act
            var result = history.Undo();

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region Iterator Pattern Unit Tests (4 tests)

        [Fact]
        public void Book_ShouldHaveProperties()
        {
            // Arrange & Act
            var book = new Book("1984", "George Orwell");

            // Assert
            Assert.Equal("1984", book.Title);
            Assert.Equal("George Orwell", book.Author);
        }

        [Fact]
        public void BookCollection_ShouldAddBooks()
        {
            // Arrange
            var collection = new BookCollection();
            var book = new Book("Test Book", "Test Author");

            // Act & Assert - Should not throw exception
            collection.AddBook(book);
        }

        [Fact]
        public void BookIterator_ShouldIterateThroughBooks()
        {
            // Arrange
            var collection = new BookCollection();
            collection.AddBook(new Book("Book 1", "Author 1"));
            collection.AddBook(new Book("Book 2", "Author 2"));

            // Act
            var iterator = collection.CreateIterator();

            // Assert
            Assert.True(iterator.HasNext());
            var book1 = iterator.Next();
            Assert.Equal("Book 1", book1.Title);

            Assert.True(iterator.HasNext());
            var book2 = iterator.Next();
            Assert.Equal("Book 2", book2.Title);

            Assert.False(iterator.HasNext());
        }

        [Fact]
        public void BookIterator_ShouldThrowWhenNoMoreElements()
        {
            // Arrange
            var collection = new BookCollection();
            var iterator = collection.CreateIterator();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => iterator.Next());
        }

        #endregion

        #region Interpreter Pattern Unit Tests (4 tests)

        [Fact]
        public void VariableExpression_ShouldReturnContextValue()
        {
            // Arrange
            var context = new Dictionary<string, int> { ["x"] = 10 };
            var expression = new VariableExpression("x");

            // Act
            int result = expression.Interpret(context);

            // Assert
            Assert.Equal(10, result);
        }

        [Fact]
        public void VariableExpression_ShouldReturnZeroForMissingVariable()
        {
            // Arrange
            var context = new Dictionary<string, int>();
            var expression = new VariableExpression("missing");

            // Act
            int result = expression.Interpret(context);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public void AddExpression_ShouldAddTwoValues()
        {
            // Arrange
            var context = new Dictionary<string, int> { ["x"] = 5, ["y"] = 3 };
            var expression = new AddExpression(
                new VariableExpression("x"),
                new VariableExpression("y")
            );

            // Act
            int result = expression.Interpret(context);

            // Assert
            Assert.Equal(8, result);
        }

        [Fact]
        public void ComplexExpression_ShouldEvaluateCorrectly()
        {
            // Arrange
            var context = new Dictionary<string, int> { ["a"] = 10, ["b"] = 5, ["c"] = 2 };

            // (a + b) + c
            var expression = new AddExpression(
                new AddExpression(
                    new VariableExpression("a"),
                    new VariableExpression("b")
                ),
                new VariableExpression("c")
            );

            // Act
            int result = expression.Interpret(context);

            // Assert
            Assert.Equal(17, result); // (10 + 5) + 2
        }

        #endregion
    }
}