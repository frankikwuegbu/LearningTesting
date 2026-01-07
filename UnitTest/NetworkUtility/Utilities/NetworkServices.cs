using NetworkUtility.Utilities;

namespace NetworkUtility.Ping;

public class NetworkServices
{
    public string PingHost()
    {
        return "...ping reply 192.168.10.12";
    }

    public int PingReplyTime(int a, int b)
    {
        return a + b;
    }

    public DateTime TimeOfPing()
    {
        return DateTime.Now;
    }

    public IpHeader FlagChanger()
    {
        var header = new IpHeader
        {
            Flag = true
        };
        return header;
    }

    public IEnumerable<IpHeader> RecentPingHeaders()
    {
        IEnumerable<IpHeader> pingHeaders = new[]
        {
            new IpHeader
            {
                Version = 6,
                Ttl = 13,
                Flag = true
            },

            new IpHeader
            {
                Version = 4,
                Ttl = 10,
                Flag = true
            },

            new IpHeader
            {
                Version = 6,
                Ttl = 3,
                Flag = true
            }
        };
        return pingHeaders;
    }
}
