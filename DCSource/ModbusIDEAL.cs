using System.Net;
using System.Threading.Tasks;
using System.IO.Ports;
using brom.Modbus;
using BromDomain;

namespace brom.DCSource;
public class ModbusIDEAL : IDCSource, IDisposable
{

    // private int id = 0x62;

    // private double _maxVoltage;

    // private double _maxCurrent;


    // Devide 1024 = 10bit
    // 24V = 1024

    // private string _portName;

    private ModbusSerialIO _modbus;



    public void Connect(string Port)
    {

        _modbus = ModbusSerialIO.GetInstance(Port);
        _modbus.Connect();


    }


    public bool CheckDevice(int id)
    {

        try
        {
            //  ReadRS485Address(id);
            SetUp(id);
        }

        catch (Exception ex)
        {
            return false;
        }

        return true;

    }

    public void Auto(int id)
    {
        //Для включения цифрового режима управления БП
        //необходимо отправить в порт 

        _modbus.WriteSingleCoil(id, 0x0401, true);
        System.Threading.Thread.Sleep(10);

        _modbus.WriteSingleCoil(id, 0x0400, true);

        System.Threading.Thread.Sleep(10);
    }

        public void Manual(int id)
    {
        //Для включения цифрового режима управления БП
        //необходимо отправить в порт 

        _modbus.WriteSingleCoil(id, 0x0401, false);
        System.Threading.Thread.Sleep(10);

        _modbus.WriteSingleCoil(id, 0x0400, false);

        System.Threading.Thread.Sleep(10);
    }


    public void SetUp(int id, bool current = false)
    {
        // //Для включения цифрового режима управления БП
        // //необходимо отправить в порт 

        // _modbus.WriteSingleCoil(id, 0x0401, true);
        // System.Threading.Thread.Sleep(10);

        // _modbus.WriteSingleCoil(id, 0x0400, true);

        // System.Threading.Thread.Sleep(10);

        //сбросить предельный  ток и напряжение

        _modbus.WriteSingleRegister(id, 0x0801, 0);
        System.Threading.Thread.Sleep(10);

        _modbus.WriteSingleRegister(id, 0x0800, 0);
        System.Threading.Thread.Sleep(10);


        if (!current)
        {


            _modbus.WriteSingleRegister(id, 0x0801, 0xFFF);
        }

        else
        {
            _modbus.WriteSingleRegister(id, 0x0800, 0xFFF);
        }




        System.Threading.Thread.Sleep(10);
    }

    public ushort ReadVoltage(int id)
    {
        var res = _modbus.ReadInputRegisters<ushort>(id, 0x0501, 1);
        //return res.ToArray()[0] * (_maxCurrent / 1024f);
        return res.ToArray()[0];
    }

    public ushort ReadCurrent(int id)
    {
        var res = _modbus.ReadInputRegisters<ushort>(id, 0x0500, 1);
        // return res.ToArray()[0] * (_maxVoltage / 1024f);
        return res.ToArray()[0];
    }

    public void WriteVoltage(int id, short val)
    {

        // var val = (short)(value / (_maxVoltage / 4095f));
        _modbus.WriteSingleRegister(id, 0x0800, val);
    }

    public void WriteCurrent(int id, short value)
    {

        //var val = (short)(value / (_maxCurrent / 4095f));
        _modbus.WriteSingleRegister(id, 0x0801, value);
    }

    public void Disconnect()
    {
        _modbus.Disconnect();
        //IsAvailable = false;
    }

    // 0x01 0x0400-0x0401 Read relay output register
    public byte[] ReadRelayOutput(int id)
    {

        var res = _modbus.ReadCoils(id, 0x0400, 2);
        return res.ToArray();
    }

    // 0x04 0x0500-0x0501 Read AD input register

    public ushort[] ReadADInput(int id)
    {

        var res = _modbus.ReadInputRegisters<ushort>(id, 0x0500, 2);
        return res.ToArray();
    }

    // 0x05 0x0400-0x0401 Write a single relay output register
    public void WriteSingleRelayOutput()
    {
        // _modbus.WriteSingleCoil(id, 0x0400, true);
        // _modbus.WriteSingleCoil(id, 0x0401, true);
    }

    // 0x03
    // 0x0007 Read module RS485 communication address register
    // 0x0800-0x0801 Read DAC output register

    public ushort ReadRS485Address(int id)
    {

        var val = _modbus.ReadHoldingRegister<ushort>(id, 0x0700, 1);
        return val[0];
    }

    public ushort[] ReadDACOutput(int id)
    {
        var val = _modbus.ReadHoldingRegister<ushort>(id, 0x0800, 2);
        return val.ToArray();
    }


    //0x06

    // 0x0000 Write module reset register
    // 0x0005 Write module RS485 hardware mode register
    // 0x0006 Write module RS485 baud rate register
    // 0x0007 Write module RS485 communication address register
    // 0x0800-0x0801 Write DAC output register

    public async Task WriteResetAsync()
    {

    }

    public async Task WriteRS485ModeAsync()
    {

    }

    public async Task WriteRS485BoudRateAsync()
    {

    }

    public void WriteRS485Address()
    {

    }

    public void WriteDACOutput(int id, short val)
    {
        //_modbus.WriteSingleRegister(id, 0x0801, (short)31328);
        _modbus.WriteSingleRegister(id, 0x0800, val);
        //_modbus.WriteSingleRegister(id, 0x0801, (short)2000);

    }





    public void Dispose()
    {
        //_modbus.Disconnect();
        _modbus.Dispose();
    }

}
