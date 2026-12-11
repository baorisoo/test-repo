namespace Lab5
{
    class Program
    {
        static void Main(string[] args)
        {
            ReportStore store = new ReportStore();
            IReportStore cached = new CachedReportStore(store);

            Console.WriteLine(cached.Read("R1"));
            Console.WriteLine(cached.Read("R1"));

            Console.WriteLine(store.Reads);
            
            
            ExternalPublisher sdk = new ExternalPublisher();
            ISender adapter = new PublisherAdapter(sdk);
            Notify(adapter, "Отчёт готов");
            
            Console.WriteLine(sdk.Payloads[0]["message"]);
            
            
            Report report = new Report("Лабораторные", 18);

            IOutput console = new ConsoleOutput();
            BufferOutput buffer = new BufferOutput();

            ReportView view1 = new Summary(console);
            ReportView view2 = new Summary(buffer);
            ReportView view3 = new Detailed(console);
            ReportView view4 = new Detailed(buffer);

            view1.Show(report);
            view2.Show(report);
            view3.Show(report);
            view4.Show(report);
        }
        
        static void Notify(ISender sender, string text)
        {
            sender.Send(text);
        }
    }
}