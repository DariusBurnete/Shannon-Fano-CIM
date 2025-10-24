using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shannon_Fano_CIM
{
    class EncodePlus
    {
        Int32[] contoare = new Int32[256];
        public string FilePathIn { get; }
        public string FilePathOut { get; }

        public (byte Byte, int Count)[] SortedCounts { get; private set; } = [];
        public string[] Codes { get; private set; } = new string[256];

        public EncodePlus(string filePathIn, string filePathOut)
        {
            FilePathIn = filePathIn;
            FilePathOut = filePathOut;
        }

        public void EstablishStatistic()
        {
            using (var reader = new BitReader(FilePathIn))
            {
                long fileSize = new FileInfo(FilePathIn).Length * 8;
                while (fileSize > 0)
                {
                    uint bByte = reader.ReadNBits(8);
                    contoare[bByte]++;
                    fileSize -= 8;
                }
                SortedCounts = contoare
                .Select((count, index) => (Byte: (byte)index, Count: count))
                .OrderByDescending(x => x.Count)
                .ToArray();
            }
        }

        private void AssignCodes((byte Byte, int Count)[] codes, int start, int end, string b)
        {
            int length = end - start;
            if(length <= 0) return;
            if(length == 1)
            {
                Codes[codes[start].Byte] = b == "" ? "0" : b;
                return;
            }

            int sumaTotalaContoare = 0;
            for(int i = start; i < end; i++) sumaTotalaContoare += codes[i].Count;

            int rightHalfSum = sumaTotalaContoare / 2;
            int leftHalfSum = codes[start].Count;
            int split = start + 1;

            while(split < end && leftHalfSum < rightHalfSum)
            {
                leftHalfSum += codes[split].Count;
                split++;
            }

            AssignCodes(codes, start, split, b + "0");
            AssignCodes(codes, split, end, b + "1");
        }

        private void BuildCodesWithSFAlgorithm()
        {
            var symbols = SortedCounts.Where(x => x.Count > 0).ToArray();
            AssignCodes(symbols, 0, symbols.Length, "");
        }

        public void MakeModel() 
        {
            EstablishStatistic();
            BuildCodesWithSFAlgorithm();
        }
    
    }
}
