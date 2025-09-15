using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JlcScadaCore
{
    class Program
    {
        static async Task Main(string[] args)
        {
            IPlcDriver plcDriver = new DummyPlcDriver();
            plcDriver.Connect("127.0.0.1", 5000);

            var tags = new List<Tag>
            {
                new Tag { Name="MotorSpeed", Address="D100", DataType="INT" },
                new Tag { Name="MotorRun", Address="M10", DataType="BOOL" }
            };

            var scanManager = new ScanManager(plcDriver, tags, 1000); // 1초마다 읽기
            await scanManager.StartAsync();
        }
    }
}
