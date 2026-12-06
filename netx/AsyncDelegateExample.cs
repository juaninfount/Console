using System;
using System.Threading.Tasks;

// Delegado asincrónico que retorna Task<int>
delegate Task<int> AsyncSampleDelegate(string data);

public class AsyncDelegateExample
{
    public static async Task Main()
    {

        

        // Crear delegados asincronos
        AsyncSampleDelegate counter = new(CountCharactersAsync);
        AsyncSampleDelegate parser  = new(ParseAsync);
        
        // Ejecutar tareas de forma asincrona
        Task<int> counterTask = counter("hello");
        Task<int> parserTask = parser("10");

        Console.WriteLine("Main thread continuing");

        // Esperar ambas tareas con await
        try
        {
            int counterResult = await counterTask;
            Console.WriteLine("Counter returned {0}", counterResult);

            int parserResult = await parserTask;
            Console.WriteLine("Parser returned {0}", parserResult);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("Done");
    }
    
    public static async Task<int> CountCharactersAsync(string text)
    {
        await Task.Delay(2000);
        Console.WriteLine("Counting characters in {0}", text);
        return text.Length;
    }
    
    public static async Task<int> ParseAsync(string text)
    {
        await Task.Delay(1000);
        Console.WriteLine("Parsing text {0}", text);
        return int.Parse(text);
    }
}