using System.Net;
using System.Runtime.CompilerServices;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NetworkingPrimitivesCore.Tests;

[TestClass]
public class IPv6AddressTests
{
    [TestMethod]
    public void IPv6Address_Size_Test() => Assert.AreEqual(16, Unsafe.SizeOf<IPv6Address>());

    [TestMethod]
    public void IPv6Address_Broadcast_Test() => Assert.AreEqual(IPv6Address.Parse("ffff:ffff:ffff:ffff:ffff:ffff:ffff:ffff"), IPv6Address.Broadcast);

    [TestMethod]
    [DataRow("fe7f:ffff:ffff:ffff:ffff:ffff:ffff:ffff", false)]
    [DataRow("fe80::", true)]
    [DataRow("febf:ffff:ffff:ffff:ffff:ffff:ffff:ffff", true)]
    [DataRow("fec0::", false)]
    public void IPv6Address_IsLinkLocal_Test(string address, bool expected)
    {
        var ipAddress = IPv6Address.Parse(address);
        Assert.AreEqual(expected, IPv6Network.LinkLocal.Contains(ipAddress));
        Assert.AreEqual(expected, ipAddress.IsLinkLocal);
    }

    [TestMethod]
    [DataRow("::", false)]
    [DataRow("::1", true)]
    [DataRow("::2", false)]
    [DataRow("::ffff:127.0.0.1", false)]
    public void IPv6Address_IsLoopback_Test(string address, bool expected) => Assert.AreEqual(expected, IPv6Address.Parse(address).IsLoopback);

    [TestMethod]
    [DataRow("feff:ffff:ffff:ffff:ffff:ffff:ffff:ffff", false)]
    [DataRow("ff00::", true)]
    [DataRow("ffff:ffff:ffff:ffff:ffff:ffff:ffff:ffff", true)]
    public void IPv6Address_IsMulticast_Test(string address, bool expected)
    {
        var ipAddress = IPv6Address.Parse(address);
        Assert.AreEqual(expected, IPv6Network.Multicast.Contains(ipAddress));
        Assert.AreEqual(expected, ipAddress.IsMulticast);
    }

    private static object[][] Test_IPAddresses() =>
    [
        ["::"],
        ["::1"],
        ["fec0::1"],
        ["2001:db8::1"],
        ["2001:db8:0:1:1:1:1:1"],
        ["2001:db8:85a3:0:1:8a2e:370:7334"],
        ["2001:db8::1:0:0:1"],
        ["::ffff:192.168.0.1"]
    ];

    [TestMethod]
    [DynamicData(nameof(Test_IPAddresses))]
    public void IPv6Address_Parse_Format_Test(string address)
    {
        var fwAddress = IPAddress.Parse(address);
        var ipAddress = IPv6Address.Parse(address);

        var expectedAddressStr = fwAddress.ToString();
        var actualAddressStr = ipAddress.ToString();

        CollectionAssert.AreEqual(fwAddress.GetAddressBytes(), ipAddress.Bytes.ToArray());
        Assert.AreEqual(expectedAddressStr, actualAddressStr);
    }
}