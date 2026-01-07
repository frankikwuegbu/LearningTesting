using FluentAssertions;
using NetworkUtility.Ping;
using NetworkUtility.Utilities;

namespace NetworkUtility.Test.NetworkServiceTest;

public class NetworkServicesTest
{
    private readonly NetworkServices _netService;
    public NetworkServicesTest()
    {
        //SUT - System Under Test
        _netService = new NetworkServices();
    }
    //xUnit test for methods that return string values
    [Fact]
    public void NetworkServices_PingHost_ReturnsPingReply()
    {
        //arrange

        //action
        var result = _netService.PingHost();

        //assert
        result.Should().NotBeNullOrWhiteSpace();
        result.Should().Contain("ping reply");
    }

    //xUnit test for methods that return integer values
    [Theory]
    [InlineData(2, 2, 4)]   //the inline data attribute is used to house the variables as well as the expected result
    public void NetworkServices_PingReplyTime_ReturnsSum(int a, int b, int expected)
    {
        //arrange

        //action
        var replyTime = _netService.PingReplyTime(a, b);

        //assert
        replyTime.Should().Be(expected);
        replyTime.Should().BeGreaterThan(0);
    }

    [Fact]
    public void NetworkServices_TimeOfPing_ReturnDateTime()
    {
        //arrange

        //action
        var timeOfPing = _netService.TimeOfPing();

        //assert
        timeOfPing.Should().BeAfter(DateTime.UtcNow);
    }

    [Fact]
    public void NetworkServices_FlagChanger_ReturnsObj()
    {
        //arrange
        var expected = new IpHeader()
        {
            Flag = true
        };
        //action
        var resultObj = _netService.FlagChanger();

        //assert
        resultObj.Should().BeOfType<IpHeader>();
        resultObj.Should().BeEquivalentTo(expected);
        resultObj.Version.Should().Be(expected.Version);
    }

    [Fact]
    public void NetworkServices_RecentPingHeaders_ReturnsIEnum()
    {
        //arrange

        //action
        var result = _netService.RecentPingHeaders();

        //assert
        result.Should().BeOfType<IpHeader[]>();
    }
}
