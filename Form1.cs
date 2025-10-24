using System.IO;
using System.Text;

namespace Shannon_Fano_CIM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void FilePathButtonWrite_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Multiselect = false;
            if (openDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }
            string filePathIn = openDialog.FileName;

            SaveFileDialog saveDialog = new SaveFileDialog();
            string fileExtension = Path.GetExtension(filePathIn) ?? string.Empty;
            if (!string.IsNullOrEmpty(fileExtension))
            {
                string ext = fileExtension.StartsWith('.') ? fileExtension.Substring(1) : fileExtension;
                saveDialog.Filter = $"{ext.ToUpper()} files (*.{ext})|*.{ext}|All files (*.*)|*.*";
                saveDialog.DefaultExt = ext;
                saveDialog.AddExtension = true;
                saveDialog.FileName = Path.GetFileName(filePathIn);
            }
            if (saveDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }
            string filePathOut = saveDialog.FileName;

            var stats = new EncodePlus(filePathIn, filePathOut);
            stats.MakeModel();

            using (var reader = new BitReader(filePathIn))
            using (var writer = new BitWriter(filePathOut))
            {
                try
                {
                    long fileSize = new FileInfo(filePathIn).Length * 8;

                    while (fileSize > 0)
                    {
                        uint bByte = reader.ReadNBits(8);
                        writer.WriteNBits(8, (int)bByte);
                        fileSize -= 8;
                    }
                }
                catch (EndOfStreamException) {}
            }
        }



    }
}
