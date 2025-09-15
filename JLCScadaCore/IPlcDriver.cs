// IPlcDriver.cs
namespace JlcScadaCore
{
    public interface IPlcDriver
    {
        bool Connect(string ip, int port);
        void Disconnect();
        object Read(string address, string dataType);
        void Write(string address, object value, string dataType);
    }
}
