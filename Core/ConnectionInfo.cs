namespace NovaCoreFramework.Core;

public class ConnectionInfo
{
    public string RemoteIpAddress { get; set; } = "";
    public int RemotePort { get; set; }
    public string LocalIpAddress { get; set; } = "";
    public int LocalPort { get; set; }
}
