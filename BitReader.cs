using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shannon_Fano_CIM
{
    class BitReader : IDisposable
    {
        private FileStream stream;
        private byte BufferReader;
        private int NumberOfReadBits;
        private bool disposed;

        public BitReader(string FilePath)
        {
            if(string.IsNullOrEmpty(FilePath))
            {
                throw new ArgumentNullException(nameof(FilePath));
            }
            stream = new FileStream(FilePath, FileMode.Open, FileAccess.Read);
            BufferReader = 0;
            NumberOfReadBits = 0;
        }

        private bool IsBufferEmpty()
        {
            if(NumberOfReadBits > 0)
            {
                return false;
            }

            int read = stream.ReadByte();
            if(read == -1)
            {
                BufferReader = 0;
                NumberOfReadBits = 0;
                return true;
            }

            BufferReader = (byte)read;
            NumberOfReadBits = 8;
            return false;
        }

        private int ReadBit()
        {
            if(IsBufferEmpty())
            {
                return -1;
            }

            int leftBit = NumberOfReadBits - 1;
            int imShiftingBit = (BufferReader >> leftBit) & 1;
            NumberOfReadBits--;

            return imShiftingBit;
        }

        public uint ReadNBits(int nr)
        {
            if(nr <= 0 || nr > 32)
            {
                throw new ArgumentOutOfRangeException(nameof(nr), "nr not between 1 and 32");
            }
            uint result = 0;
            for (int i = 0; i < nr; i++)
            {
                int imReadingBit = ReadBit();
                result = (result << 1) | (uint)imReadingBit;
            }
            return result;
        }

        public void Dispose()
        {
            if (disposed) return;
            stream?.Dispose();
            disposed = true;
        }
    }
}
