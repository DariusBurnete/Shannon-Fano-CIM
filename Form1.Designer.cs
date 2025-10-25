namespace Shannon_Fano_CIM
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            FilePathButtonWrite = new Button();
            DecompressButton = new Button();
            SuspendLayout();
            // 
            // FilePathButtonWrite
            // 
            FilePathButtonWrite.Location = new Point(22, 23);
            FilePathButtonWrite.Name = "FilePathButtonWrite";
            FilePathButtonWrite.Size = new Size(104, 39);
            FilePathButtonWrite.TabIndex = 1;
            FilePathButtonWrite.Text = "Compreseaza Fisier";
            FilePathButtonWrite.UseVisualStyleBackColor = true;
            FilePathButtonWrite.Click += FilePathButtonWrite_Click;
            // 
            // DecompressButton
            // 
            DecompressButton.Location = new Point(22, 85);
            DecompressButton.Name = "DecompressButton";
            DecompressButton.Size = new Size(104, 39);
            DecompressButton.TabIndex = 2;
            DecompressButton.Text = "Decompreseaza Fisier";
            DecompressButton.UseVisualStyleBackColor = true;
            DecompressButton.Click += DecompressButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DecompressButton);
            Controls.Add(FilePathButtonWrite);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button FilePathButtonWrite;
        private Button DecompressButton;
    }
}
