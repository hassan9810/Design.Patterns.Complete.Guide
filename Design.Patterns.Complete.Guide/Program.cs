using Design.Patterns.Complete.Guide.Behavioral;
using Design.Patterns.Complete.Guide.Creational;
using Design.Patterns.Complete.Guide.Structural;

namespace Design.Patterns.Complete.Guide
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "C# Design Patterns Demo";
            Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                       C# Design Patterns                      ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝");
            Console.WriteLine();

            bool exit = false;
            while (!exit)
            {
                ShowMainMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowCreationalPatterns();
                        break;
                    case "2":
                        ShowStructuralPatterns();
                        break;
                    case "3":
                        ShowBehavioralPatterns();
                        break;
                    case "4":
                        ShowAllPatterns();
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Thank you for exploring Design Patterns!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void ShowMainMenu()
        {
            Console.WriteLine("═══════════════════════════════════════════════════════════════");
            Console.WriteLine("                        MAIN MENU");
            Console.WriteLine("═══════════════════════════════════════════════════════════════");
            Console.WriteLine("1. Creational Patterns (5 patterns)");
            Console.WriteLine("2. Structural Patterns (7 patterns)");
            Console.WriteLine("3. Behavioral Patterns (11 patterns)");
            Console.WriteLine("4. Show All Patterns");
            Console.WriteLine("0. Exit");
            Console.WriteLine("═══════════════════════════════════════════════════════════════");
            Console.Write("Enter your choice: ");
        }

        static void ShowCreationalPatterns()
        {
            Console.Clear();
            Console.WriteLine("CREATIONAL PATTERNS");
            Console.WriteLine("═══════════════════════════════════════════════════════════════");
            Console.WriteLine("1. Singleton Pattern");
            Console.WriteLine("2. Factory Method Pattern");
            Console.WriteLine("3. Abstract Factory Pattern");
            Console.WriteLine("4. Builder Pattern");
            Console.WriteLine("5. Prototype Pattern");
            Console.WriteLine("0. Back to Main Menu");
            Console.WriteLine("═══════════════════════════════════════════════════════════════");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();
            Console.Clear();

            switch (choice)
            {
                case "1":
                    CreationalPatterns.DemonstrateSingleton();
                    break;
                case "2":
                    CreationalPatterns.DemonstrateFactoryMethod();
                    break;
                case "3":
                    CreationalPatterns.DemonstrateAbstractFactory();
                    break;
                case "4":
                    CreationalPatterns.DemonstrateBuilder();
                    break;
                case "5":
                    CreationalPatterns.DemonstratePrototype();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }

        static void ShowStructuralPatterns()
        {
            Console.Clear();
            Console.WriteLine("STRUCTURAL PATTERNS");
            Console.WriteLine("═══════════════════════════════════════════════════════════════");
            Console.WriteLine("1. Adapter Pattern");
            Console.WriteLine("2. Bridge Pattern");
            Console.WriteLine("3. Composite Pattern");
            Console.WriteLine("4. Decorator Pattern");
            Console.WriteLine("5. Facade Pattern");
            Console.WriteLine("6. Flyweight Pattern");
            Console.WriteLine("7. Proxy Pattern");
            Console.WriteLine("0. Back to Main Menu");
            Console.WriteLine("═══════════════════════════════════════════════════════════════");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();
            Console.Clear();

            switch (choice)
            {
                case "1":
                    StructuralPatterns.DemonstrateAdapter();
                    break;
                case "2":
                    StructuralPatterns.DemonstrateBridge();
                    break;
                case "3":
                    StructuralPatterns.DemonstrateComposite();
                    break;
                case "4":
                    StructuralPatterns.DemonstrateDecorator();
                    break;
                case "5":
                    StructuralPatterns.DemonstrateFacade();
                    break;
                case "6":
                    StructuralPatterns.DemonstrateFlyweight();
                    break;
                case "7":
                    StructuralPatterns.DemonstrateProxy();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }

        static void ShowBehavioralPatterns()
        {
            Console.Clear();
            Console.WriteLine("BEHAVIORAL PATTERNS");
            Console.WriteLine("═══════════════════════════════════════════════════════════════");
            Console.WriteLine("1. Chain of Responsibility Pattern");
            Console.WriteLine("2. Command Pattern");
            Console.WriteLine("3. Observer Pattern");
            Console.WriteLine("4. Strategy Pattern");
            Console.WriteLine("5. State Pattern");
            Console.WriteLine("6. Template Method Pattern");
            Console.WriteLine("7. Visitor Pattern");
            Console.WriteLine("8. Mediator Pattern");
            Console.WriteLine("9. Memento Pattern");
            Console.WriteLine("10. Iterator Pattern");
            Console.WriteLine("11. Interpreter Pattern");
            Console.WriteLine("0. Back to Main Menu");
            Console.WriteLine("═══════════════════════════════════════════════════════════════");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();
            Console.Clear();

            switch (choice)
            {
                case "1":
                    BehavioralPatterns.DemonstrateChainOfResponsibility();
                    break;
                case "2":
                    BehavioralPatterns.DemonstrateCommand();
                    break;
                case "3":
                    BehavioralPatterns.DemonstrateObserver();
                    break;
                case "4":
                    BehavioralPatterns.DemonstrateStrategy();
                    break;
                case "5":
                    BehavioralPatterns.DemonstrateState();
                    break;
                case "6":
                    BehavioralPatterns.DemonstrateTemplateMethod();
                    break;
                case "7":
                    BehavioralPatterns.DemonstrateVisitor();
                    break;
                case "8":
                    BehavioralPatterns.DemonstrateMediator();
                    break;
                case "9":
                    BehavioralPatterns.DemonstrateMemento();
                    break;
                case "10":
                    BehavioralPatterns.DemonstrateIterator();
                    break;
                case "11":
                    BehavioralPatterns.DemonstrateInterpreter();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }

        static void ShowAllPatterns()
        {
            Console.Clear();
            Console.WriteLine("RUNNING ALL DESIGN PATTERNS DEMO");
            Console.WriteLine("═══════════════════════════════════════════════════════════════");
            Console.WriteLine("This will demonstrate all 23 patterns sequentially...");
            Console.WriteLine("Press any key to start, or Esc to cancel.");

            var key = Console.ReadKey();
            if (key.Key == ConsoleKey.Escape) return;

            Console.Clear();

            // Run all creational patterns
            Console.WriteLine("DEMONSTRATING CREATIONAL PATTERNS\n");
            CreationalPatterns.DemonstrateSingleton();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            CreationalPatterns.DemonstrateFactoryMethod();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            CreationalPatterns.DemonstrateAbstractFactory();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            CreationalPatterns.DemonstrateBuilder();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            CreationalPatterns.DemonstratePrototype();

            Console.WriteLine("\n\nDEMONSTRATING STRUCTURAL PATTERNS\n");
            StructuralPatterns.DemonstrateAdapter();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            StructuralPatterns.DemonstrateBridge();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            StructuralPatterns.DemonstrateComposite();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            StructuralPatterns.DemonstrateDecorator();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            StructuralPatterns.DemonstrateFacade();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            StructuralPatterns.DemonstrateFlyweight();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            StructuralPatterns.DemonstrateProxy();

            Console.WriteLine("\n\nDEMONSTRATING BEHAVIORAL PATTERNS\n");
            BehavioralPatterns.DemonstrateChainOfResponsibility();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            BehavioralPatterns.DemonstrateCommand();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            BehavioralPatterns.DemonstrateObserver();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            BehavioralPatterns.DemonstrateStrategy();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            BehavioralPatterns.DemonstrateState();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            BehavioralPatterns.DemonstrateTemplateMethod();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            BehavioralPatterns.DemonstrateVisitor();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            BehavioralPatterns.DemonstrateMediator();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            BehavioralPatterns.DemonstrateMemento();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            BehavioralPatterns.DemonstrateIterator();
            Console.WriteLine("\n" + new string('─', 60) + "\n");
            BehavioralPatterns.DemonstrateInterpreter();

            Console.WriteLine("\n\nALL DESIGN PATTERNS DEMONSTRATION COMPLETED!");
        }
    }
}
