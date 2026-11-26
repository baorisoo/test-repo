namespace Lab4;

public interface IBallGame
{
    void Play(string[] players);
}

public class FootBall : IBallGame
{
    public void Play(string[] players)
    {
        Console.WriteLine("We're playing football");
    }
}

public class BasketBall : IBallGame
{
    public void Play(string[] players)
    {
        Console.WriteLine("We're playing basketball");
    }
}

public class BaseBall : IBallGame
{
    public void Play(string[] players)
    {
        Console.WriteLine("We're playing basketball");
    }
}

public class TheGame
{
    private IBallGame? _ballGame;
    
    public void ChooseGame(IBallGame ballGame)
    {
        _ballGame = ballGame;
    }
    
    public void PlayGame(string[] players)
    {
        if (_ballGame == null)
        {
            throw new InvalidOperationException("You must choose a game before playing");
        }
        
        _ballGame.Play(players);
    }
}
