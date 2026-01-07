namespace NetworkUtility.Utilities;

public class IpHeader
{
    public int Version { get; set; } = 4;
    public int Ttl { get; set; }
    public bool Flag { get; set; } = false;
}
