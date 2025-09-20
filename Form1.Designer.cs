namespace SFE_Explorer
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
            cbDisks = new ComboBox();
            btnRead = new Button();
            btnWrite = new Button();
            txtOutput = new TextBox();
            txtInput = new TextBox();
            btnFormat = new Button();
            SuspendLayout();
            // 
            // cbDisks
            // 
            cbDisks.FormattingEnabled = true;
            cbDisks.Location = new Point(42, 37);
            cbDisks.Name = "cbDisks";
            cbDisks.Size = new Size(340, 23);
            cbDisks.TabIndex = 0;
            // 
            // btnRead
            // 
            btnRead.Location = new Point(151, 208);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(75, 23);
            btnRead.TabIndex = 1;
            btnRead.Text = "Read";
            btnRead.UseVisualStyleBackColor = true;
            btnRead.Click += btnRead_Click;
            // 
            // btnWrite
            // 
            btnWrite.Location = new Point(266, 208);
            btnWrite.Name = "btnWrite";
            btnWrite.Size = new Size(75, 23);
            btnWrite.TabIndex = 2;
            btnWrite.Text = "Write";
            btnWrite.UseVisualStyleBackColor = true;
            btnWrite.Click += btnWrite_Click;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(523, 12);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.Size = new Size(590, 426);
            txtOutput.TabIndex = 3;
            // 
            // txtInput
            // 
            txtInput.Location = new Point(42, 100);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(100, 23);
            txtInput.TabIndex = 4;
            // 
            // btnFormat
            // 
            btnFormat.Location = new Point(280, 307);
            btnFormat.Name = "btnFormat";
            btnFormat.Size = new Size(180, 58);
            btnFormat.TabIndex = 5;
            btnFormat.Text = "Format Sector 1";
            btnFormat.UseVisualStyleBackColor = true;
            btnFormat.Click += btnFormat_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1125, 450);
            Controls.Add(btnFormat);
            Controls.Add(txtInput);
            Controls.Add(txtOutput);
            Controls.Add(btnWrite);
            Controls.Add(btnRead);
            Controls.Add(cbDisks);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbDisks;
        private Button btnRead;
        private Button btnWrite;
        private TextBox txtOutput;
        private TextBox txtInput;
        private Button btnFormat;
    }
}
