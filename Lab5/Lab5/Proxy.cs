namespace Lab5;

interface IReportStore
{
    string Read(string reportId);
}

class ReportStore: IReportStore
{
    public int Reads { get; private set; }
    
    private Dictionary<string, string> _reports = new()
    {
        {"R1", "Лабораторные"}
    };

    public string Read(string reportId)
    {
        Reads++;
        return _reports[reportId];
    }
}

class CachedReportStore: IReportStore
{
    private IReportStore _source;

    private Dictionary<string, string> _cache = new();
    
    public CachedReportStore(IReportStore source)
    {
        _source = source;
    }

    public string Read(string reportId)
    {
        if (!_cache.ContainsKey(reportId))
        {
            string report = _source.Read(reportId);
            _cache[reportId] = report;
        }
        
        return _cache[reportId];
    }
}
