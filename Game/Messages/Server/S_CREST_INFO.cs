using System.Collections.Generic;
using System.IO;

namespace Tera.Game.Messages
{
    public class S_CREST_INFO : ParsedMessage
    {
        internal S_CREST_INFO(TeraMessageReader reader) : base(reader)
        {
            var count = reader.ReadUInt16();
            var offset = reader.ReadUInt16();
            PointsMax = reader.ReadUInt32();
            PointsUsed = reader.ReadUInt32();

            if (count == 0) { return; }

            const int entrySize = 9;
            if (offset < 4)
            {
                throw new InvalidDataException("S_CREST_INFO has an invalid glyph offset.");
            }

            var entryOffset = offset - 4L;
            var remaining = reader.BaseStream.Length - entryOffset;
            if (entryOffset < reader.BaseStream.Position
                || entryOffset > reader.BaseStream.Length
                || remaining / entrySize < count)
            {
                throw new EndOfStreamException("S_CREST_INFO glyph list is truncated.");
            }

            reader.BaseStream.Position = entryOffset;
            for (var i = 1; i <= count; i++)
            {
                reader.Skip(4); //offset pointer & next member offset
                var id = reader.ReadUInt32();
                var enabled = (reader.ReadByte() & 1) != 0;
                Glyphs[id]=enabled;
            }
        }

        public uint PointsMax { get; }
        public uint PointsUsed { get; }
        public Dictionary<uint,bool> Glyphs { get; } = new Dictionary<uint,bool>();
    }
}
