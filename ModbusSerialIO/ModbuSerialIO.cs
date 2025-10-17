using System.IO;
using System.IO.Ports;
using System;
using System.Collections.Generic;
using FluentModbus;

using System.Threading;
using System.Diagnostics;

namespace brom.Modbus;
/*
Class 0

    FC03: ReadHoldingRegisters
    FC16: WriteMultipleRegisters

Class 1

    FC01: ReadCoils
    FC02: ReadDiscreteInputs
    FC04: ReadInputRegisters
    FC05: WriteSingleCoil
    FC06: WriteSingleRegister

Class 2

    FC23: ReadWriteMultipleRegisters

*/
public class ModbusSerialIO : IDisposable
{
    private static Dictionary<string, ModbusSerialIO> ListModbusClients = new Dictionary<string, ModbusSerialIO>();

    private ModbusRtuClient _client;
    private string _portName;
    private static object conchStatic = new object();
    private object conchIstance = new object();
    private bool disposed = false;

    ModbusEndianness orderByte;



    private ModbusSerialIO(string portName)
    {
        _client = new ModbusRtuClient()
        {

        };
        _portName = portName;

    }

    public void Connect(ModbusEndianness orderByte = ModbusEndianness.BigEndian)
    {
      if(this._client.IsConnected ){  
        if(this.orderByte != orderByte) {throw new Exception("Can't connect, another OrderByte");}
        }

      if (!this._client.IsConnected) { this._client.Connect(_portName, orderByte); this.orderByte = orderByte;} //Source
        // if (!this._client.IsConnected) { this._client.Connect(_portName, ModbusEndianness.LittleEndian); } //Pump
     // if (!this._client.IsConnected) { this._client.Connect(_portName, val);} 

    
    }

    public void Disconnect()
    {
        if (this._client.IsConnected) { this._client.Close(); }
    }

    private void SetPortSetting(int boudRate = 9600, Parity parity = Parity.None, StopBits stopBits = StopBits.One, Handshake handshake = Handshake.None)
    {
        this.Disconnect();

        _client.BaudRate = boudRate;
        _client.Parity = parity;
        _client.Handshake = handshake;
        _client.StopBits = stopBits;
        _client.ReadTimeout = 8000;
        _client.WriteTimeout = 8000;

    }

    public static ModbusSerialIO GetInstance(string PortName)
    {
        lock (conchStatic)
        {
            if (ListModbusClients.ContainsKey(PortName))
            {
                var mserial = ListModbusClients[PortName];
                return mserial;
            }
            else
            {
                ModbusSerialIO port = new ModbusSerialIO(PortName);
                ListModbusClients.Add(PortName, port);
                port.SetPortSetting();
                return port;
            }
        }

    }

    public Span<T> ReadHoldingRegister<T>(int id, int startingAddress, int count) where T : unmanaged
    {

        try
        {
            Monitor.TryEnter(conchIstance, TimeSpan.FromSeconds(3));
            return _client.ReadHoldingRegisters<T>(id, startingAddress, count);
        }
        finally
        {
            Monitor.Exit(conchIstance);
        }
    }

    public void WriteMultipleRegisters<T>(int id, int startingAddress, T[] dataset) where T : unmanaged
    {

        try
        {
            Monitor.TryEnter(conchIstance, TimeSpan.FromSeconds(3));
            _client.WriteMultipleRegisters<T>(id, startingAddress, dataset);
        }
        finally
        {
            Monitor.Exit(conchIstance);
        }
    }

    public Span<byte> ReadCoils(int id, int startingAddress, int quantity)
    {

        try
        {
            Monitor.TryEnter(conchIstance, TimeSpan.FromSeconds(3));
            return _client.ReadCoils(id, startingAddress, quantity);
        }
        finally
        {
            Monitor.Exit(conchIstance);

        }
    }

    public Span<byte> ReadDiscreteInputs(int id, int startingAddress, int quantity)
    {

        try
        {
            Monitor.TryEnter(conchIstance, TimeSpan.FromSeconds(3));
            return _client.ReadDiscreteInputs(id, startingAddress, quantity);
        }
        finally
        {
            Monitor.Exit(conchIstance);

        }
    }

    public Span<T> ReadInputRegisters<T>(int id, int startingAddress, int count) where T : unmanaged
    {

        try
        {
            Monitor.TryEnter(conchIstance, TimeSpan.FromSeconds(3));
            return _client.ReadInputRegisters<T>(id, startingAddress, count);
        }
        finally
        {
            Monitor.Exit(conchIstance);

        }
    }

    public void WriteSingleCoil(int id, int startingAddress, bool val)
    {

        try
        {
            Monitor.TryEnter(conchIstance, TimeSpan.FromSeconds(3));
            _client.WriteSingleCoil(id, startingAddress, val);
        }
        finally
        {
            Monitor.Exit(conchIstance);

        }
    }

    public void WriteSingleRegister(int id, int startingAddress, short val)
    {

        try
        {
            Monitor.TryEnter(conchIstance, TimeSpan.FromSeconds(3));
            _client.WriteSingleRegister(id, startingAddress, val);
        }
        finally
        {
            Monitor.Exit(conchIstance);

        }
    }

    public Span<TRead> ReadWriteMultipleRegisters<TRead, TWrite>(int id, int readStartingAddress, int readCount, int writeStartingAddress, TWrite[] dataset)
        where TRead : unmanaged
        where TWrite : unmanaged
    {

        try
        {
            Monitor.TryEnter(conchIstance, TimeSpan.FromSeconds(3));
            return _client.ReadWriteMultipleRegisters<TRead, TWrite>(id, readStartingAddress, readCount, writeStartingAddress, dataset);
        }
        finally
        {
            Monitor.Exit(conchIstance);

        }
    }



    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (disposed) return;

        if (disposing)
        {
            lock (conchStatic)
            {
                lock (conchIstance) { Disconnect(); }
            }

        }
        disposed = true;

    }

    ~ModbusSerialIO()
    {
        Dispose(false);
    }



}
