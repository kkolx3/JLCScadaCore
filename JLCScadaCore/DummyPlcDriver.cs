// DummyPlcDriver.cs
using System;

namespace JlcScadaCore
{
    public class DummyPlcDriver : IPlcDriver
    {
        private Random random = new Random();
        public bool Connect(string ip, int port) => true;
        public void Disconnect() { }

        public object Read(string address, string dataType)
        {
            return dataType switch
            {
                "INT" => random.Next(0, 1000),   // 0~999 사이 랜덤 숫자
                "BOOL" => random.Next(0, 2) == 1, // true/false 랜덤
                _ => null
            };
        }

        public void Write(string address, object value, string dataType)
        {
            Console.WriteLine($"[Dummy] Write {value} to {address} ({dataType})");
        }
    }
}
