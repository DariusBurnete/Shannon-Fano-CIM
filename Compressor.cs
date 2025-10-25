using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shannon_Fano_CIM
{
    class Compressor
    {
        public void Compress(string filePathIn, string filePathOut)
        {
            var stats = new EncodePlus(filePathIn, filePathOut);
            stats.MakeModel();

            var symbols = stats.SortedCounts.Where(x => x.Count > 0).ToArray();
            var contoare = new int[256];
            foreach(var symbol in symbols) contoare[symbol.Byte] = symbol.Count;

            using (var reader = new BitReader(filePathIn))
            using (var writer = new BitWriter(filePathOut))
            {
                writer.WriteNBits(1, 0);

                for(int i = 0; i<256; i++)
                {
                    int contor = contoare[i];
                    int scriereMarimeContorSimbol = contor == 0 ? 0 : (contor <= 255 ? 1 : 2);
                    writer.WriteNBits(2, scriereMarimeContorSimbol);
                }

                for(int i = 0; i<256; i++)
                {
                    int contorAparitieSimbol = contoare[i];
                    if(contorAparitieSimbol == 0) continue;
                    if(contorAparitieSimbol <= 255)
                    {
                        writer.WriteNBits(8, (byte)contorAparitieSimbol);
                    }
                    else
                    {
                        int limita = Math.Min(contorAparitieSimbol, 65535);
                        writer.WriteNBits(16, limita);
                    }
                }

                
                long fileSize = new FileInfo(filePathIn).Length * 8;

                while (fileSize > 0)
                {
                    uint bByte = reader.ReadNBits(8);
                    string code = stats.Codes[bByte];

                    for (int k = 0; k < code.Length; k++) writer.WriteNBits(1, code[k] == '1' ? 1 : 0);

                    fileSize -= 8;
                }
                
            }
        }
    }
}
