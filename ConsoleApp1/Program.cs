
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {

        static async Task Main(string[] args)
        {
            //Algorithms.KeyPair.TestCase2();
            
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

            // DELEGADOS
            //ConsoleApp1.TestClass.TestDelegates();                                            
           await ConsoleApp1.TestClass.TestDelegate2();

            // Linq
            //ConsoleApp1.TestClass.TestLinqSamples();
            
            // crypto - rfc2898
            //ConsoleApp1.TestClass.Rfc2898Test(args);

            //ConsoleApp1.TestClass.TestRecord2();

            //ConsoleApp1.TestClass.TestSwitchExpression();

            //ConsoleApp1.TestClass.TestPatternMatchingCollections();
            //ConsoleApp1.TestClass.TestCatchingWithFilter();

        }
    }
}
