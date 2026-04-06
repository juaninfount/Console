using System;

namespace netx
{
    /*
        * En este ejemplo se muestra la sobrecarga de métodos, es decir, la capacidad de definir múltiples métodos 
        con el mismo nombre (firma) pero con diferentes parámetros. 
        * En este caso, se han definido tres métodos Add que aceptan diferentes tipos de datos (double, int y long) y realizan la suma correspondiente. 
        * Además, se ha definido un método Concat para concatenar dos cadenas de texto.
    */
    public static class Overloading
    {        
        public static string Add(double x, double y)
        {
            return (x + y).ToString();
        }

        public static string Add(int x, int y)
        {
            return (x + y).ToString();
        }

        public static string Add(long x, long y)
        {
            return (x + y).ToString();
        }

        public static string Concat(string str1, string str2)
        {
            return (str1 + str2);
        }
    }
}