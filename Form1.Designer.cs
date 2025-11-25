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
            txtOutput = new TextBox();
            btn_format = new Button();
            btn_refresh = new Button();
            btn_prev = new Button();
            btn_next = new Button();
            lbl_paging = new Label();
            textBox1 = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(271, 12);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.Size = new Size(590, 491);
            txtOutput.TabIndex = 3;
            // 
            // btn_format
            // 
            btn_format.Location = new Point(12, 12);
            btn_format.Name = "btn_format";
            btn_format.Size = new Size(106, 39);
            btn_format.TabIndex = 5;
            btn_format.Text = "Write Header";
            btn_format.UseVisualStyleBackColor = true;
            btn_format.Click += btnFormat_Click;
            // 
            // btn_refresh
            // 
            btn_refresh.Location = new Point(271, 525);
            btn_refresh.Name = "btn_refresh";
            btn_refresh.Size = new Size(75, 23);
            btn_refresh.TabIndex = 6;
            btn_refresh.Text = "Refresh";
            btn_refresh.UseVisualStyleBackColor = true;
            btn_refresh.Click += button1_Click;
            // 
            // btn_prev
            // 
            btn_prev.Location = new Point(367, 525);
            btn_prev.Name = "btn_prev";
            btn_prev.Size = new Size(75, 23);
            btn_prev.TabIndex = 7;
            btn_prev.Text = "Previous";
            btn_prev.UseVisualStyleBackColor = true;
            btn_prev.Click += button2_Click_1;
            // 
            // btn_next
            // 
            btn_next.Location = new Point(566, 525);
            btn_next.Name = "btn_next";
            btn_next.Size = new Size(75, 23);
            btn_next.TabIndex = 8;
            btn_next.Text = "Next";
            btn_next.UseVisualStyleBackColor = true;
            btn_next.Click += button3_Click;
            // 
            // lbl_paging
            // 
            lbl_paging.AutoSize = true;
            lbl_paging.Location = new Point(470, 529);
            lbl_paging.Name = "lbl_paging";
            lbl_paging.Size = new Size(66, 15);
            lbl_paging.TabIndex = 9;
            lbl_paging.Text = "0 of 696969";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(667, 525);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Sectors";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 10;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // button1
            // 
            button1.Location = new Point(12, 57);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 11;
            button1.Text = "CreateNewFile";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 564);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(lbl_paging);
            Controls.Add(btn_next);
            Controls.Add(btn_prev);
            Controls.Add(btn_refresh);
            Controls.Add(btn_format);
            Controls.Add(txtOutput);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtOutput;
        private Button btn_format;
        private Button btn_refresh;
        private Button btn_prev;
        private Button btn_next;
        private Label lbl_paging;
        private TextBox textBox1;
        private Button button1;
    }
}
