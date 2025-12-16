namespace WinForms.Array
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
            textBox1 = new TextBox();
            label1 = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            button1 = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 49);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(273, 389);
            textBox1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Location = new Point(12, 19);
            label1.Name = "label1";
            label1.Size = new Size(273, 27);
            label1.TabIndex = 1;
            label1.Text = "กรอกข้อมลูตัวเลข";
            // 
            // button1
            // 
            button1.Location = new Point(309, 49);
            button1.Name = "button1";
            button1.Size = new Size(156, 65);
            button1.TabIndex = 2;
            button1.Text = "ประมวลผล";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(570, 78);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 3;
            // 
            // label3
            // 
            label3.Font = new Font("Leelawadee UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(492, 51);
            label3.Name = "label3";
            label3.Size = new Size(229, 36);
            label3.TabIndex = 4;
            label3.Text = "จำนวนข้อมลู";
            // 
            // label4
            // 
            label4.Font = new Font("Leelawadee UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(492, 87);
            label4.Name = "label4";
            label4.Size = new Size(119, 27);
            label4.TabIndex = 5;
            label4.Text = "ผลรวม";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.Font = new Font("Leelawadee UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(489, 131);
            label5.Name = "label5";
            label5.Size = new Size(119, 27);
            label5.TabIndex = 6;
            label5.Text = "ค่าเฉลี่ย";
            // 
            // label6
            // 
            label6.Font = new Font("Leelawadee UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(489, 222);
            label6.Name = "label6";
            label6.Size = new Size(119, 27);
            label6.TabIndex = 8;
            label6.Text = "ค่าสูงสุด";
            // 
            // label7
            // 
            label7.Font = new Font("Leelawadee UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(492, 178);
            label7.Name = "label7";
            label7.Size = new Size(119, 27);
            label7.TabIndex = 7;
            label7.Text = "ค่าต่ำสุด";
            // 
            // button2
            // 
            button2.Location = new Point(309, 382);
            button2.Name = "button2";
            button2.Size = new Size(134, 56);
            button2.TabIndex = 9;
            button2.Text = "Array 2 มิติ";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(555, 308);
            button3.Name = "button3";
            button3.Size = new Size(116, 59);
            button3.TabIndex = 10;
            button3.Text = "Jagged Array";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "แบบทดสอบArray";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Label label1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button button1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button button2;
        private Button button3;
    }
}
