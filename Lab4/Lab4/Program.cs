namespace Lab4
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var game = new TheGame();
            
            game.ChooseGame(new BasketBall());
            string[] players1 = { "Justin", "Michael", "Luke" };
            game.PlayGame(players1);

            Console.WriteLine();
            
            IHandler assembler = new Assembler();
            IHandler packer = new Packer();
            
            assembler.SetNextHandler(packer);

            var gift1 = new Request(RequestType.Assemble);
            var gift2 = new Request(RequestType.Pack);
            
            assembler.HandleRequest(gift1);
            assembler.HandleRequest(gift2);

            Console.WriteLine();
            
            string[] players2 = { "Justin", "Michael", "Luke" };
            IIterator<string> iterator = new ArrayIterator<string>(players2);

            while (iterator.HasNext())
            {
                Console.WriteLine(iterator.Next());
            }
        }
    }
}
