namespace Lab5;

class Report
{
    public string Title { get; set; }
    public int Submitted { get; set; }

    public Report(string title, int submitted)
    {
        Title = title;
        Submitted = submitted;
    }
}

interface IOutput
{
    void Write(string text);
}

class ConsoleOutput: IOutput
{
    public void Write(string text)
    {
        Console.WriteLine(text);
    }
}

class BufferOutput: IOutput
{
    public List<string> Messages { get; } = new();

    public void Write(string text)
    {
        Messages.Add(text);
    }
}

abstract class ReportView
{
    protected IOutput _output;

    protected ReportView(IOutput output)
    {
        _output = output;
    }

    public void Show(Report report)
    {
        string text = Format(report);
        _output.Write(text);
    }

    protected abstract string Format(Report report);
}

class Summary: ReportView
{
    public Summary(IOutput output) : base(output) {}

    protected override string Format(Report report)
    {
        return $"{report.Title}: {report.Submitted} работ";
    }
}

class Detailed: ReportView
{
    public Detailed(IOutput output) : base(output) {}

    protected override string Format(Report report)
    {
        return $"Отчёт '{report.Title}'. Сдано работ: {report.Submitted}";
    }
}