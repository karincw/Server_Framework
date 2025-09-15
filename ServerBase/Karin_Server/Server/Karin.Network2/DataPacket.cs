using System;

namespace Karin.Network
{
    public abstract class DataPacket
    {
        public abstract ushort Deserialize(ArraySegment<byte> buffer, int offset); // 역직렬화 (바이트 배열 -> 데이터)
        public abstract ushort Serialize(ArraySegment<byte> buffer, int offset); // 직렬화 (데이터 -> 바이트 배열)
    }

    #region DataPacket 예제
    //public class Room : DataPacket
    //{
    //    public string testValue;

    //    public override ushort Deserialize(ArraySegment<byte> buffer, int offset)
    //    {
    //        ushort process = 0;
    //        process += PacketUtillity.ReadStringData(buffer, offset + process, out testValue);

    //        return process;
    //    }

    //    public override ushort Serialize(ArraySegment<byte> buffer, int offset)
    //    {
    //        ushort process = 0;
    //        process += PacketUtillity.AppendStringData(testValue, buffer, offset + process);

    //        return process;
    //    }
    //}
    #endregion
}
