using CommandLine;

class Program
{
    static void Main(string[] args)
    {
        Parser.Default.ParseArguments<Options>(args)
            .WithParsed<Options>(o =>
            {
                Console.WriteLine($"Processing {o.Input}");
            });
    }
}

class Options
{
    [Option('i', "input", Required = true, HelpText = "Input file to process.")]
    public string Input { get; set; }
}