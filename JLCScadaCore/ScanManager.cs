// ScanManager.cs
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JlcScadaCore
{
    public class ScanManager
    {
        private readonly IPlcDriver plc;
        private readonly List<Tag> tags;
        private readonly int scanIntervalMs;
        private bool isRunning;

        public ScanManager(IPlcDriver plcDriver, List<Tag> tagList, int intervalMs = 1000)
        {
            plc = plcDriver;
            tags = tagList;
            scanIntervalMs = intervalMs;
        }

        public async Task StartAsync()
        {
            isRunning = true;
            while (isRunning)
            {
                foreach (var tag in tags)
                {
                    tag.Value = plc.Read(tag.Address, tag.DataType);
                    tag.Timestamp = DateTime.Now;
                    tag.Quality = "Good";

                    Console.WriteLine($"[{tag.Timestamp:HH:mm:ss}] {tag.Name} = {tag.Value}");
                }
                await Task.Delay(scanIntervalMs);
            }
        }

        public void Stop() => isRunning = false;
    }
}
