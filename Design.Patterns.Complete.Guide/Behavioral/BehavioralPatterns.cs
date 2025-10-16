namespace Design.Patterns.Complete.Guide.Behavioral
{
    public class BehavioralPatterns
    {
        #region Chain of Responsibility
        public static void DemonstrateChainOfResponsibility()
        {
            Console.WriteLine("CHAIN OF RESPONSIBILITY - Expense Approval");
            var teamLead = new TeamLeadHandler();
            var manager = new ManagerHandler();
            teamLead.SetNext(manager);

            teamLead.HandleExpense(new ExpenseRequest { Amount = 500, Description = "Office Supplies" });
            teamLead.HandleExpense(new ExpenseRequest { Amount = 2500, Description = "New Laptop" });
        }

        public abstract class ExpenseHandler
        {
            protected ExpenseHandler nextHandler;
            public void SetNext(ExpenseHandler handler) => nextHandler = handler;
            public abstract void HandleExpense(ExpenseRequest request);
        }

        public class ExpenseRequest { public decimal Amount { get; set; } public string Description { get; set; } }

        public class TeamLeadHandler : ExpenseHandler
        {
            public override void HandleExpense(ExpenseRequest request)
            {
                if (request.Amount <= 1000)
                    Console.WriteLine($"Team Lead: APPROVED ${request.Amount} for {request.Description}");
                else if (nextHandler != null)
                {
                    Console.WriteLine("Escalating to Manager...");
                    nextHandler.HandleExpense(request);
                }
            }
        }

        public class ManagerHandler : ExpenseHandler
        {
            public override void HandleExpense(ExpenseRequest request) =>
                Console.WriteLine($"Manager: APPROVED ${request.Amount} for {request.Description}");
        }
        #endregion

        #region Command Pattern
        public static void DemonstrateCommand()
        {
            Console.WriteLine("COMMAND PATTERN - Smart Home System");
            var light = new Light();
            var remote = new RemoteControl();

            var turnOn = new TurnOnCommand(light);
            var turnOff = new TurnOffCommand(light);

            remote.ExecuteCommand(turnOn);
            remote.ExecuteCommand(turnOff);
            remote.UndoLastCommand();
        }

        public interface ICommand { void Execute(); void Undo(); }

        public class Light
        {
            private bool isOn = false;
            public void TurnOn() { isOn = true; Console.WriteLine("Light ON"); }
            public void TurnOff() { isOn = false; Console.WriteLine("Light OFF"); }
        }

        public class TurnOnCommand : ICommand
        {
            private Light light;
            public TurnOnCommand(Light light) => this.light = light;
            public void Execute() => light.TurnOn();
            public void Undo() => light.TurnOff();
        }

        public class TurnOffCommand : ICommand
        {
            private Light light;
            public TurnOffCommand(Light light) => this.light = light;
            public void Execute() => light.TurnOff();
            public void Undo() => light.TurnOn();
        }

        public class RemoteControl
        {
            private Stack<ICommand> commandHistory = new Stack<ICommand>();

            public void ExecuteCommand(ICommand command)
            {
                command.Execute();
                commandHistory.Push(command);
            }

            public void UndoLastCommand()
            {
                if (commandHistory.Count > 0)
                {
                    commandHistory.Pop().Undo();
                    Console.WriteLine("Command undone");
                }
            }
        }
        #endregion

        #region Observer Pattern
        public static void DemonstrateObserver()
        {
            Console.WriteLine("OBSERVER PATTERN - Stock Monitoring");
            var stock = new Stock("AAPL", 150m);
            var trader = new StockTrader("Warren");

            stock.Attach(trader);
            stock.Price = 155m;
            stock.Price = 145m;
        }

        public class Stock
        {
            private List<IStockObserver> observers = new List<IStockObserver>();
            private string symbol; private decimal price;

            public Stock(string symbol, decimal price) { this.symbol = symbol; this.price = price; }

            public void Attach(IStockObserver observer) => observers.Add(observer);

            public decimal Price
            {
                get => price;
                set
                {
                    if (price != value)
                    {
                        price = value;
                        Console.WriteLine($"{symbol}: ${price}");
                        observers.ForEach(o => o.Update(symbol, price));
                    }
                }
            }
        }

        public interface IStockObserver { void Update(string symbol, decimal price); }

        public class StockTrader : IStockObserver
        {
            private string name;
            public StockTrader(string name) => this.name = name;

            public void Update(string symbol, decimal price) =>
                Console.WriteLine($"{name}: Received {symbol} price update: ${price}");
        }
        #endregion

        #region Strategy Pattern
        public static void DemonstrateStrategy()
        {
            Console.WriteLine("STRATEGY PATTERN - Payment Processing");
            var cart = new ShoppingCart();

            cart.SetPaymentStrategy(new CreditCardStrategy());
            cart.Pay(100m);

            cart.SetPaymentStrategy(new PayPalStrategy());
            cart.Pay(50m);
        }

        public interface IPaymentStrategy { void Pay(decimal amount); }

        public class CreditCardStrategy : IPaymentStrategy
        {
            public void Pay(decimal amount) => Console.WriteLine($"Credit Card: Paid ${amount}");
        }

        public class PayPalStrategy : IPaymentStrategy
        {
            public void Pay(decimal amount) => Console.WriteLine($"PayPal: Paid ${amount}");
        }

        public class ShoppingCart
        {
            private IPaymentStrategy paymentStrategy;

            public void SetPaymentStrategy(IPaymentStrategy strategy) => paymentStrategy = strategy;
            public void Pay(decimal amount) => paymentStrategy.Pay(amount);
        }
        #endregion

        #region State Pattern
        public static void DemonstrateState()
        {
            Console.WriteLine("STATE PATTERN - Vending Machine");
            var machine = new VendingMachine();
            machine.InsertCoin(1.5m);
            machine.SelectProduct("Coke");
            machine.DispenseProduct();
        }

        public class VendingMachine
        {
            private IVendingMachineState currentState;
            private decimal insertedAmount = 0;

            public VendingMachine() => currentState = new IdleState();

            public void SetState(IVendingMachineState state) => currentState = state;
            public void InsertCoin(decimal amount) => currentState.InsertCoin(this, amount);
            public void SelectProduct(string product) => currentState.SelectProduct(this, product);
            public void DispenseProduct() => currentState.DispenseProduct(this);

            public decimal InsertedAmount { get => insertedAmount; set => insertedAmount = value; }
        }

        public interface IVendingMachineState
        {
            void InsertCoin(VendingMachine machine, decimal amount);
            void SelectProduct(VendingMachine machine, string product);
            void DispenseProduct(VendingMachine machine);
        }

        public class IdleState : IVendingMachineState
        {
            public void InsertCoin(VendingMachine machine, decimal amount)
            {
                Console.WriteLine($"Coin inserted: ${amount}");
                machine.InsertedAmount = amount;
                machine.SetState(new CoinInsertedState());
            }

            public void SelectProduct(VendingMachine machine, string product) =>
                Console.WriteLine("Insert coins first");

            public void DispenseProduct(VendingMachine machine) =>
                Console.WriteLine("Insert coins and select product first");
        }

        public class CoinInsertedState : IVendingMachineState
        {
            public void InsertCoin(VendingMachine machine, decimal amount) =>
                Console.WriteLine($"Additional coin: ${amount}");

            public void SelectProduct(VendingMachine machine, string product)
            {
                Console.WriteLine($"Selected: {product}");
                machine.SetState(new ProductSelectedState());
            }

            public void DispenseProduct(VendingMachine machine) =>
                Console.WriteLine("Select product first");
        }

        public class ProductSelectedState : IVendingMachineState
        {
            public void InsertCoin(VendingMachine machine, decimal amount) => 
                Console.WriteLine($"More coins: ${amount}");

            public void SelectProduct(VendingMachine machine, string product) =>
                Console.WriteLine($"Changed to: {product}");

            public void DispenseProduct(VendingMachine machine)
            {
                Console.WriteLine("Dispensing product...");
                machine.InsertedAmount = 0;
                machine.SetState(new IdleState());
                Console.WriteLine("Transaction complete!");
            }
        }
        #endregion

        #region Template Method Pattern
        public static void DemonstrateTemplateMethod()
        {
            Console.WriteLine("TEMPLATE METHOD - Data Processing");
            DataProcessor csvProcessor = new CSVProcessor();
            csvProcessor.ProcessData();

            DataProcessor jsonProcessor = new JSONProcessor();
            jsonProcessor.ProcessData();
        }

        public abstract class DataProcessor
        {
            public void ProcessData()
            {
                var data = ReadData();
                var processed = Process(data);
                SaveData(processed);
            }

            protected abstract string[] ReadData();
            protected abstract string[] Process(string[] data);
            protected abstract void SaveData(string[] data);
        }

        public class CSVProcessor : DataProcessor
        {
            protected override string[] ReadData()
            {
                Console.WriteLine("Reading CSV data...");
                return new[] { "Ahmed,27", "Hassan,10" };
            }

            protected override string[] Process(string[] data)
            {
                Console.WriteLine("Processing CSV...");
                return data.Select(d => d.ToUpper()).ToArray();
            }

            protected override void SaveData(string[] data) =>
                Console.WriteLine($"Saved {data.Length} CSV records");
        }

        public class JSONProcessor : DataProcessor
        {
            protected override string[] ReadData()
            {
                Console.WriteLine("Reading JSON data...");
                return new[] { "{\"name\":\"Andres\"}", "{\"name\":\"Iniesta\"}" };
            }

            protected override string[] Process(string[] data)
            {
                Console.WriteLine("Processing JSON...");
                return data.Select(d => d.Replace("\"", "")).ToArray();
            }

            protected override void SaveData(string[] data) =>
                Console.WriteLine($"Saved {data.Length} JSON records");
        }
        #endregion

        #region Visitor Pattern
        public static void DemonstrateVisitor()
        {
            Console.WriteLine("VISITOR PATTERN - Shape Processing");
            var shapes = new List<IShape> { new Circle(5), new Rectangle(4, 6) };

            var areaCalculator = new AreaCalculatorVisitor();
            shapes.ForEach(s => s.Accept(areaCalculator));
            Console.WriteLine($"Total area: {areaCalculator.TotalArea:F2}");
        }

        public interface IShapeVisitor { void Visit(Circle circle); void Visit(Rectangle rectangle); }
        public interface IShape { void Accept(IShapeVisitor visitor); }

        public class Circle : IShape
        {
            public double Radius { get; set; }
            public Circle(double radius) => Radius = radius;
            public void Accept(IShapeVisitor visitor) => visitor.Visit(this);
        }

        public class Rectangle : IShape
        {
            public double Width { get; set; }
            public double Height { get; set; }
            public Rectangle(double width, double height) { Width = width; Height = height; }
            public void Accept(IShapeVisitor visitor) => visitor.Visit(this);
        }

        public class AreaCalculatorVisitor : IShapeVisitor
        {
            public double TotalArea { get; private set; }

            public void Visit(Circle circle)
            {
                var area = Math.PI * circle.Radius * circle.Radius;
                Console.WriteLine($"Circle area: {area:F2}");
                TotalArea += area;
            }

            public void Visit(Rectangle rectangle)
            {
                var area = rectangle.Width * rectangle.Height;
                Console.WriteLine($"Rectangle area: {area:F2}");
                TotalArea += area;
            }
        }
        #endregion

        #region Mediator Pattern
        public static void DemonstrateMediator()
        {
            Console.WriteLine("MEDIATOR PATTERN - Chat Room");
            var chatRoom = new ChatRoom();
            var ahmed = new User("Ahmed", chatRoom);
            var hassan = new User("Hassan", chatRoom);

            ahmed.SendMessage("Hello Hassan!");
            hassan.SendMessage("Hi Ahmed!");
        }

        public interface IChatMediator { void SendMessage(string message, User user); }

        public class ChatRoom : IChatMediator
        {
            private List<User> users = new List<User>();

            public void AddUser(User user) => users.Add(user);

            public void SendMessage(string message, User sender)
            {
                Console.WriteLine($"{sender.Name}: {message}");
                users.Where(u => u != sender).ToList()
                    .ForEach(u => u.ReceiveMessage(message, sender));
            }
        }

        public class User
        {
            public string Name { get; private set; }
            private IChatMediator mediator;

            public User(string name, IChatMediator mediator)
            {
                Name = name;
                this.mediator = mediator;
                if (mediator is ChatRoom chatRoom) chatRoom.AddUser(this);
            }

            public void SendMessage(string message) => mediator.SendMessage(message, this);

            public void ReceiveMessage(string message, User sender) =>
                Console.WriteLine($"{Name} received from {sender.Name}: {message}");
        }
        #endregion

        #region Memento Pattern
        public static void DemonstrateMemento()
        {
            Console.WriteLine("MEMENTO PATTERN - Text Editor");
            var editor = new TextEditor();
            var history = new TextEditorHistory();

            editor.Write("Hello");
            history.SaveState(editor.CreateMemento());

            editor.Write(" World");
            Console.WriteLine($"Current: \"{editor.Content}\"");

            var memento = history.Undo();
            if (memento != null)
            {
                editor.RestoreFromMemento(memento);
                Console.WriteLine($"After undo: \"{editor.Content}\"");
            }
        }

        public class TextEditorMemento
        {
            public string Content { get; private set; }
            public TextEditorMemento(string content) => Content = content;
        }

        public class TextEditor
        {
            public string Content { get; private set; } = "";

            public void Write(string text)
            {
                Content += text;
                Console.WriteLine($"Wrote: \"{text}\"");
            }

            public TextEditorMemento CreateMemento() => new TextEditorMemento(Content);
            public void RestoreFromMemento(TextEditorMemento memento) => Content = memento.Content;
        }

        public class TextEditorHistory
        {
            private Stack<TextEditorMemento> undoStack = new Stack<TextEditorMemento>();

            public void SaveState(TextEditorMemento memento) => undoStack.Push(memento);

            public TextEditorMemento Undo() =>
                undoStack.Count > 0 ? undoStack.Pop() : null;
        }
        #endregion

        #region Iterator Pattern
        public static void DemonstrateIterator()
        {
            Console.WriteLine("ITERATOR PATTERN - Book Collection");
            var library = new BookCollection();
            library.AddBook(new Book("1984", "Orwell"));
            library.AddBook(new Book("Granada", "Radwa Ashour"));

            var iterator = library.CreateIterator();
            while (iterator.HasNext())
            {
                var book = iterator.Next();
                Console.WriteLine($"{book.Title} by {book.Author}");
            }
        }

        public class Book
        {
            public string Title { get; set; }
            public string Author { get; set; }
            public Book(string title, string author) { Title = title; Author = author; }
        }

        public interface IIterator<T> { bool HasNext(); T Next(); }

        public class BookCollection
        {
            private List<Book> books = new List<Book>();

            public void AddBook(Book book)
            {
                books.Add(book);
                Console.WriteLine($"Added: {book.Title}");
            }

            public IIterator<Book> CreateIterator() => new BookIterator(books);
        }

        public class BookIterator : IIterator<Book>
        {
            private List<Book> books;
            private int position = -1;

            public BookIterator(List<Book> books) => this.books = books;

            public bool HasNext() => position + 1 < books.Count;

            public Book Next()
            {
                if (!HasNext()) throw new InvalidOperationException("No more elements");
                return books[++position];
            }
        }
        #endregion

        #region Interpreter Pattern
        public static void DemonstrateInterpreter()
        {
            Console.WriteLine("INTERPRETER PATTERN - Expression Evaluator");
            var context = new Dictionary<string, int> { ["x"] = 10, ["y"] = 5 };

            // x + y
            Expression expr = new AddExpression(
                new VariableExpression("x"),
                new VariableExpression("y")
            );

            Console.WriteLine($"x + y = {expr.Interpret(context)}");
        }

        public abstract class Expression { public abstract int Interpret(Dictionary<string, int> context); }

        public class VariableExpression : Expression
        {
            private string variable;
            public VariableExpression(string variable) => this.variable = variable;

            public override int Interpret(Dictionary<string, int> context) =>
                context.ContainsKey(variable) ? context[variable] : 0;
        }

        public class AddExpression : Expression
        {
            private Expression left, right;
            public AddExpression(Expression left, Expression right) { this.left = left; this.right = right; }

            public override int Interpret(Dictionary<string, int> context) =>
                left.Interpret(context) + right.Interpret(context);
        }
        #endregion
    }
}