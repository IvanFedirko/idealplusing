
public interface IDCSource
{
    public void Connect(string port);

    public void SetUp(int id, bool current = false);

    public void Auto(int id);
    public void Manual(int id);

    public bool CheckDevice(int id);

    public ushort ReadVoltage(int id);

    public ushort ReadCurrent(int id);

    public void WriteVoltage(int id, short value);

    public void WriteCurrent(int id, short value);

    public ushort ReadRS485Address(int id);


}