



int id = 0x62;
ModbusIDEAL source = new ModbusIDEAL();
source.Connect("/dev/ttyUSB.2");


for (int i = 0; i < 1; i++)
{
    Console.WriteLine($"Ток {source.ReadCurrent(id) * (50f / 1024f)}");
    Console.WriteLine($"Напряжение {source.ReadVoltage(id) * (24f / 1024f)}");
}

source.Auto(id);
source.SetUp(id,false);



// var cur = 80f;
// var val = (short)(cur / (200f / 4095f));
// source.WriteCurrent(id, val);
// Console.WriteLine($"Задаем {cur}");

// var volt = 0f;
//  var val = (short)(volt / (15f / 4095f));
//  source.WriteVoltage(id, val);

// Console.WriteLine($"Задаем {volt}");

// Console.WriteLine($"Ток {source.ReadCurrent(id) * (200f / 1024f)}");
// Console.WriteLine($"Напряжение {source.ReadVoltage(id) * (15f / 1024f)}");




// Console.WriteLine($"{source.ReadCurrent(id) * (200 / 1024f)}");
// Console.WriteLine($"{source.ReadVoltage(id) * (15 / 1024f)}");
//ModbusIDEAL source = new ModbusIDEAL(0x04, "/dev/ttyUSB.2");

//var res = source.ReadRelayOutput(id);
//
//var len = res.Length;
////Console.WriteLine(res[0]);
//
//
////Voltage 24/1024*val , Current 50/1024*val
//var AD = source.ReadADInput(id);
//Console.WriteLine("ReadADInput");
//Console.WriteLine($"Current {0.048828125 * AD[0]}");
//Console.WriteLine($"Voltage {0.0234375 * AD[1]}");
//
//var Relay = source.ReadRelayOutput(id);
//Console.WriteLine($"Length: {Relay.Length}, Value: {Relay[0]}");
//
//var DACOut = source.ReadDACOutput(id);
//Console.WriteLine($"Length: {DACOut.Length}, Value: {DACOut[0]} {DACOut[1]}");



//source.WriteDACOutput();

//source.WriteSingleRelayOutput();


