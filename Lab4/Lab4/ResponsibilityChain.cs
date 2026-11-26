namespace Lab4;

public enum RequestType
{
    Assemble,
    Pack
}

public class Request
{
    public RequestType Type { get; }
    public Request(RequestType type)
    {
        Type = type;
    }
}

public interface IHandler
{
    void SetNextHandler(IHandler nextHandler);
    void HandleRequest(Request request);
}

public class Assembler : IHandler
{
    private IHandler? _nextHandler;

    public void SetNextHandler(IHandler nextHandler)
    {
        _nextHandler = nextHandler;
    }

    public void HandleRequest(Request request)
    {
        if (request.Type == RequestType.Assemble)
        {
            Console.WriteLine("Assembler handled the request");
        }
        else if (_nextHandler != null)
        {
            _nextHandler.HandleRequest(request);
        }
    }
}

public class Packer : IHandler
{
    private IHandler? _nextHandler;

    public void SetNextHandler(IHandler nextHandler)
    {
        _nextHandler = nextHandler;
    }

    public void HandleRequest(Request request)
    {
        if (request.Type == RequestType.Pack)
        {
            Console.WriteLine("Packer handled the request");
        }
        else if (_nextHandler != null)
        {
            _nextHandler.HandleRequest(request);
        }
    }
}