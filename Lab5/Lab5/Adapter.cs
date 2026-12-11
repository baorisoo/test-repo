namespace Lab5;

interface ISender
{
    void Send(string text);
}

class ExternalPublisher
{
    public List<Dictionary<string, string>> Payloads { get; } = new();

    public void Publish(Dictionary<string, string> body)
    {
        Payloads.Add(body);
    }
}

class PublisherAdapter: ISender
{
    private ExternalPublisher _sdk;

    public PublisherAdapter(ExternalPublisher sdk)
    {
        _sdk = sdk;
    }

    public void Send(string text)
    {
        var body = new Dictionary<string, string>
        {
            { "message", text }
        };

        _sdk.Publish(body);
    }
}