using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shannon_Fano_CIM
{
    class Decompressor
    {
        private struct Node
        {
            public int Left;
            public int Right;
            public int Symbol;
            public Node(int left, int right, int symbol)
            {
                Left = left;
                Right = right;
                Symbol = symbol;
            }
        }

        public void Decompress(string filePathIn, string filePathOut)
        {
            using(var reader = new BitReader(filePathIn))
            {
                int indicatorMarimeSimbol = (int)reader.ReadNBits(1);

                int[] citireMarimeContorSimbol = new int[256];
                for(int i = 0; i<256; i++)
                {
                    citireMarimeContorSimbol[i] = (int)reader.ReadNBits(2);
                }

                int[] contoare = new int[256];
                for(int i = 0; i<256; i++)
                {
                    int marimeContorSimbol = citireMarimeContorSimbol[i];
                    if(marimeContorSimbol == 0)
                    {
                        contoare[i] = 0;
                        continue;
                    }
                    contoare[i] = marimeContorSimbol == 1 ? (int)reader.ReadNBits(8) : (int)reader.ReadNBits(16);
                }

                var symbols = contoare
                    .Select((count, index) => (Byte: (byte)index, Count: count))
                    .Where(x => x.Count > 0)
                    .OrderByDescending(x => x.Count)
                    .ToArray();

                var encoder = new EncodePlus(filePathIn, filePathOut);
                encoder.AssignCodes(symbols, 0, symbols.Length, "");
                string[] codes = encoder.Codes;

                var nodes = new List<Node> { new Node(-1, -1, -1) };

                foreach(var symbol in symbols)
                {
                    string code = codes[symbol.Byte];
                    int node = 0;
                    foreach(char bit in code)
                    {
                        if(bit == '0')
                        {
                            if (nodes[node].Left == -1)
                            {
                                int indexNewNode = nodes.Count;
                                var parent = nodes[node];
                                parent.Left = indexNewNode;
                                nodes[node] = parent;
                                nodes.Add(new Node(-1, -1, -1));
                            }
                            node = nodes[node].Left;
                        }
                        else
                        {
                            if (nodes[node].Right == -1)
                            {
                                int newIndex = nodes.Count;
                                var parent = nodes[node];
                                parent.Right = newIndex;
                                nodes[node] = parent;
                                nodes.Add(new Node(-1, -1, -1));
                            }
                            node = nodes[node].Right;
                        }
                    }

                    var leaf = nodes[node];
                    leaf.Symbol = symbol.Byte;
                    nodes[node] = leaf;
                }

                long symbolsTotalSum = symbols.Sum(x => x.Count);
                using (var writer = new BitWriter(filePathOut))
                {
                    long writtenSymbols = 0;
                    int currentNodeIndex = 0;

                    while (writtenSymbols < symbolsTotalSum)
                    {
                        uint bit = (uint)reader.ReadNBits(1);
                        currentNodeIndex = bit == 0 ? nodes[currentNodeIndex].Left : nodes[currentNodeIndex].Right;

                        int symbol = nodes[currentNodeIndex].Symbol;
                        if(symbol != -1)
                        {
                            writer.WriteNBits(8, (byte)symbol);
                            writtenSymbols++;
                            currentNodeIndex = 0;
                        }
                    }
                }
            }
        }
    }
}
