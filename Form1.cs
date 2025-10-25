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

            var compress = new Compressor();
            compress.Compress(filePathIn, filePathOut);
        }

        private void DecompressButton_Click(object sender, EventArgs e)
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
                saveDialog.FileName = Path.GetFileNameWithoutExtension(filePathIn);
            }
            if (saveDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }
            string filePathOut = saveDialog.FileName;

            var decompress = new Decompressor();
            decompress.Decompress(filePathIn, filePathOut);
        }


    }
}
