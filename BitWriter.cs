using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shannon_Fano_CIM
{
    class BitWriter : IDisposable
    {
        private FileStream stream;
        private byte BufferWrite;
        private int NumberOfBitsWrite;
        private bool disposed;

        public BitWriter(string filePath)
        {
            if(string.IsNullOrEmpty(filePath))
            {
                throw new ArgumentNullException(nameof(filePath));
            }
            stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            BufferWrite = 0;
            NumberOfBitsWrite = 8;
        }

        private bool IsBufferFull()
        {
            return NumberOfBitsWrite == 0;
        }

        private void WriteBit(int value)
        {
            int rightBit = value & 1;

            BufferWrite = (byte)((BufferWrite << 1) | rightBit);
            NumberOfBitsWrite--;

            if (IsBufferFull())
            {
                stream.WriteByte(BufferWrite);
                BufferWrite = 0;
                NumberOfBitsWrite = 8;
            }
        }

        public void WriteNBits(int nr, int value)
        {
            if (nr <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(nr), "nr at least 1");
            }
            for(int i = nr - 1; i >= 0; i--)
            {
                int rightBit = (value >> i) & 1;
                WriteBit(rightBit);
            }
        }

        public void Dispose()
        {

            if (disposed) return;

            if (NumberOfBitsWrite != 8)
            {
                byte toWrite = (byte)(BufferWrite << NumberOfBitsWrite);
                stream.WriteByte(toWrite);
                BufferWrite = 0;
                NumberOfBitsWrite = 8;
            }

            stream?.Dispose();
            disposed = true;
        }
    }
}
