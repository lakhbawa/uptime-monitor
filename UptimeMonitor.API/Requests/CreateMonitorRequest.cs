namespace UptimeMonitor.API.Requests;

public class CreateMonitorRequest
{
    public Guid Id { get; set; }

    public string Title { get; set; }
    
    public Guid UserId { get; set; }
    
    public required string Target { get; set; }
}