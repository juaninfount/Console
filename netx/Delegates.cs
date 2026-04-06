using System;/////////////////////////////////////////////////////
using System.Threading;

namespace netx
{   
    /* 
         Los delegados proveen una forma de encapsular métodos y permitir su invocación de manera flexible. 
         En este ejemplo, se han definido delegados para representar operaciones de suma, multiplicación y concatenación.
         Los delegados son las bases para eventos, los cuales son convenciones efectivas para agregar y remover
         codigo handler a ser invocado cuando un evento ocurre.5         
        Se definen delegados para representar estas operaciones y un delegado para sumar elementos de un array.
    */
    public class Delegates
    {
        #region  "Sumas"

        public static string TaskAdd1(int x, int y)
        {
            var result = Overloading.Add(x, y);
            System.Threading.Thread.Sleep(1000);
            Console.WriteLine("Task 1 completed");
            return result;
        }

        public static string TaskAdd2(double x, double y)
        {
            var result = Overloading.Add(x, y);
            System.Threading.Thread.Sleep(1000);
            Console.WriteLine("Task 2 completed");
            return result;
        }

        public static string TaskAdd3(Int64 x, Int64 y)
        {
            var result = Overloading.Add(x, y);
            System.Threading.Thread.Sleep(1000);
            Console.WriteLine("Task 3 completed");
            return result;
        }

        #endregion

        #region  "Multiplicacion"

        public static int TaskMultiplication(int x, int y)
        {
            System.Threading.Thread.Sleep(1000);
            Console.WriteLine("Task multiplication completed");
            return (x * y);
        }

        public static double TaskMultiplication(double x, double y)
        {
            System.Threading.Thread.Sleep(1000);
            Console.WriteLine("Task multiplication completed");
            return (x * y);
        }

        public static long TaskMultiplication(long x, long y)
        {
            System.Threading.Thread.Sleep(1000);
            Console.WriteLine("Task multiplication completed");
            return (x * y);
        }

        #endregion

        #region  "Concatenacion"

        public static string Task4(string s1, string s2)
        {
            var result = Overloading.Concat(s1, s2);
            System.Threading.Thread.Sleep(1000);
            Console.WriteLine("Task 4 completed");
            return result;
        }

        #endregion

        #region Delegates Section

        public delegate string ResultToString<T, M>(T t, M m);
        public delegate T Multiplicator<T, S>(T t, S s);
        
        public delegate int ArraySumDelegate(int[] numbers);
            
        #endregion

    }    

}