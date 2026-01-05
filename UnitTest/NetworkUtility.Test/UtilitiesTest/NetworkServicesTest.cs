using FluentAssertions;
using NetworkUtility.Ping;

namespace NetworkUtility.Test.NetworkServiceTest;

public class NetworkServicesTest
{
    //xUnit test for methods that return string values
    [Fact]
    public static void NetworkServices_PingHost_ReturnsPingReply()
    {
        //arrange
        var netService = new NetworkServices();

        //action
        var result = netService.PingHost();

        //assert
        result.Should().NotBeNullOrWhiteSpace();
        result.Should().Contain("ping reply");
    }

    //xUnit test for methods that return integer values
    [Theory]
    [InlineData(2, 2, 4)]   //the inline data attribute is used to house the variables as well as the expected result
    public static void NetworkServices_PingReplyTime_ReturnsSum(int a, int b, int expected)
    {
        //arrange
        var netService = new NetworkServices();

        //action
        var replyTime = netService.PingReplyTime(a, b);

        //assert
        replyTime.Should().Be(expected);
        replyTime.Should().BeGreaterThan(0);
    }
}
