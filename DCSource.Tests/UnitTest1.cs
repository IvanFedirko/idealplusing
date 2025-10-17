
namespace DCSource.Tests;

[TestClass]
public class UnitTest1
{
    
    
    static ModbusIDEAL source = new ModbusIDEAL(0x62, "/dev/ttyUSB.1");
    
    [TestMethod]
    public void ReadRelayOutputTest()
    {
     

        var res = source.ReadRelayOutput();

        Assert.AreEqual(0, res[0]);
    }

       [TestMethod]
    public void ReadADInputTest()
    {
     

        var res = source.ReadADInput();

        Assert.AreEqual(0, res[0]);
    }
}