using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace TestBackSlovar;

public  class Program
{
 
    public static ServiceProvider? ServiceProviders { get; set; }
    
    static void Main(string[] args)
    {
        ServiceProviders = new ServiceCollection()
            .AddLogging(configure => configure.AddConsole())
            .AddSingleton<IWordKeyRepository, WordKeyRepository>()
            .AddSingleton<IParagraphRepository, ParagraphRepository>()     
            .AddSingleton<IMorphology,Morphology>()
            .AddTransient<IControl,Control>()
            .BuildServiceProvider();
        
        var logger = ServiceProviders.GetService<ILoggerFactory>()!.CreateLogger<Program>();
        logger.LogDebug("Start DI");
        var work = new Work();
        work.Run();
    }
}

public class Work
{
    public void Run()
    {
        Console.WriteLine("Start");
        
        var ic = Program.ServiceProviders!.GetService<IControl>()!;

        //var wr = ic.TestMorph("барка");

        //foreach (var s in wr)
        //{
        //   Console.WriteLine($"{s}");      
        //}
        
        Console.WriteLine("----------------------------------------------------------------");
        
        var res = ic.FindWord("барки");

        foreach (var s in res)
        {
            Console.WriteLine($"{s}");       
        }
        
        
        var res2 = ic.FindParagraphs("барки");
        
        foreach (var fp in res2)
        {
            if (fp.Paragraphs == null ) continue;
            
            foreach (var p in fp.Paragraphs)
            {
                Console.WriteLine(
                    $" {p.ParagraphId} \n {p.WordKeyId} \n {p.Word} \n {p.IndexPar} \n {p.ParagraphStr} \n {p.ReplaceStr} \n\n");
            }
        }

        Console.WriteLine("End");

    }
}