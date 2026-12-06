
using System;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {

        static async Task Main(string[] args)
        {
           
            /*
            */
            //ConsoleApp1.TestClass.TestConsoleService();
            
            // testing queue
            //ConsoleApp1.TestClass.TestQueue();

            // testing stack
            //ConsoleApp1.TestClass.TestStack();

            //var d = new DateTime(2021,8,1).AddMonths(-1);
            //Console.WriteLine(d.ToString());

            //ConsoleApp1.TestClass.TestRecord();

            // ESTRUCTURA DE DATOS
            //ConsoleApp1.TestClass.DSA();

        

            
            // crypto - rfc2898
            //ConsoleApp1.TestClass.Rfc2898Test(args);

            //ConsoleApp1.TestClass.TestRecord2();

            //ConsoleApp1.TestClass.TestSwitchExpression();

            //ConsoleApp1.TestClass.TestPatternMatchingCollections();
            //ConsoleApp1.TestClass.TestCatchingWithFilter();

            Console.Clear();
            bool whileLoop = true;
            while (whileLoop)
            {
                Console.WriteLine("\n");
                Console.WriteLine("\nSelect an option to test:");
                Console.WriteLine("1. Test Delegates");
                Console.WriteLine("2. Test Linq Samples");
                Console.WriteLine("3. Test KeyPair Algorithms");
                Console.WriteLine("4. Netx - New Features");
                Console.WriteLine("e. Exit");                
                
                string option = Console.ReadLine();
                option = option.ToLower();
                Console.Clear();
                switch (option)
                {
                    case "1":    
                        ConsoleApp1.TestClass.TestDelegates();                    
                        await ConsoleApp1.TestClass.TestDelegate2();
                        break;
                    case "2":
                        ConsoleApp1.TestClass.TestLinqSamples();
                        break;
                    case "3":
                        Algorithms.KeyPair.TestCase1();
                        Algorithms.KeyPair.TestCase2();
                        break;
                    case "4":
                        ConsoleApp1.TestClass.TestInitOnlySetter();
                        ConsoleApp1.TestClass.TestMatchPattern();
                        ConsoleApp1.TestClass.TestSwitchExpression();   
                        ConsoleApp1.TestClass.TestPatternMatchingCollections();
                        break;
                    case "e":
                        whileLoop = false;
                        break;                
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
                           
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();

        }
    }
}
