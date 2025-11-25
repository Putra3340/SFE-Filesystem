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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            lbl_paging = new Label();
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
            // 
            // btnWrite
            // 
            btnWrite.Location = new Point(266, 208);
            btnWrite.Name = "btnWrite";
            btnWrite.Size = new Size(75, 23);
            btnWrite.TabIndex = 2;
            btnWrite.Text = "Write";
            btnWrite.UseVisualStyleBackColor = true;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(523, 12);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.Size = new Size(590, 386);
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
            btnFormat.Location = new Point(42, 285);
            btnFormat.Name = "btnFormat";
            btnFormat.Size = new Size(180, 58);
            btnFormat.TabIndex = 5;
            btnFormat.Text = "Format Sector 1";
            btnFormat.UseVisualStyleBackColor = true;
            btnFormat.Click += btnFormat_Click;
            // 
            // button1
            // 
            button1.Location = new Point(523, 415);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 6;
            button1.Text = "Refresh";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(726, 415);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 7;
            button2.Text = "Previous";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // button3
            // 
            button3.Location = new Point(935, 415);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 8;
            button3.Text = "Next";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // lbl_paging
            // 
            lbl_paging.AutoSize = true;
            lbl_paging.Location = new Point(834, 419);
            lbl_paging.Name = "lbl_paging";
            lbl_paging.Size = new Size(66, 15);
            lbl_paging.TabIndex = 9;
            lbl_paging.Text = "0 of 696969";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1125, 450);
            Controls.Add(lbl_paging);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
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
        private Button button1;
        private Button button2;
        private Button button3;
        private Label lbl_paging;
    }
}
