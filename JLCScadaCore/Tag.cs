// Tag.cs
using System;

namespace JlcScadaCore
{
    public class Tag
    {
        public string Name { get; set; }       // 태그 이름 (예: MotorSpeed)
        public string Address { get; set; }    // PLC 주소 (예: D100)
        public string DataType { get; set; }   // 데이터 타입 (INT, BOOL 등)
        public object Value { get; set; }      // 현재 값
        public DateTime Timestamp { get; set; } // 갱신 시간
        public string Quality { get; set; }    // Good/Bad 상태
    }
}
