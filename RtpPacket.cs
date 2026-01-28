using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace SIP
{
   public class RtpPacket
    {
        #region properties

        public int PayloadStartPosition { get; set; }

        public int PayloadLength { get; set; }

        public byte Version { get; set; }

        public bool Padding { get; set; }

        public bool Extension { get; set; }

        public byte NumberOfCCs { get; set; }

        public bool Marker { get; set; }

        public byte PayloadType { get; set; }

        public ushort SequenceNumber { get; set; }

        public uint Timestamp { get; set; }

        public uint SyncSourceId { get; set; }

        public List<uint> _contributingSourceIds{ get; set; }

        public byte[] data { get; set; }
        #endregion

        public byte[] GetPayload()
        {
            var buffer = new MemoryStream(this.PayloadLength);
            buffer.Write(data, this.PayloadStartPosition, this.PayloadLength);
            return buffer.GetBuffer();
        }
    }
}
