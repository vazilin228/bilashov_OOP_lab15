namespace bilashov_OOP_lab15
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            tbA = new TextBox();
            tbB = new TextBox();
            tbC = new TextBox();
            btnCalc = new Button();
            lblResult = new Label();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            textBox6 = new TextBox();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label4 = new Label();
            btnTime = new Button();
            tabPage3 = new TabPage();
            lblT3 = new Label();
            tbNum = new TextBox();
            btnT3 = new Button();
            tabPage4 = new TabPage();
            tbDay = new TextBox();
            lblT4 = new Label();
            btnT4 = new Button();
            tabPage5 = new TabPage();
            tbN = new TextBox();
            lblT5 = new Label();
            btnT5 = new Button();
            tabPage6 = new TabPage();
            tbArr = new TextBox();
            lblT6 = new Label();
            btnT6 = new Button();
            tabPage7 = new TabPage();
            tbText = new TextBox();
            lblT7 = new Label();
            btnT7 = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            tabPage5.SuspendLayout();
            tabPage6.SuspendLayout();
            tabPage7.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 30);
            label1.Name = "label1";
            label1.Size = new Size(70, 20);
            label1.TabIndex = 0;
            label1.Text = "Змінна а";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(194, 30);
            label2.Name = "label2";
            label2.Size = new Size(71, 20);
            label2.TabIndex = 1;
            label2.Text = "Змінна b";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(335, 30);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 2;
            label3.Text = "Змінна c";
            // 
            // tbA
            // 
            tbA.Location = new Point(14, 64);
            tbA.Name = "tbA";
            tbA.Size = new Size(125, 27);
            tbA.TabIndex = 3;
            tbA.TextChanged += textBox1_TextChanged;
            // 
            // tbB
            // 
            tbB.Location = new Point(156, 64);
            tbB.Name = "tbB";
            tbB.Size = new Size(125, 27);
            tbB.TabIndex = 4;
            // 
            // tbC
            // 
            tbC.Location = new Point(298, 64);
            tbC.Name = "tbC";
            tbC.Size = new Size(125, 27);
            tbC.TabIndex = 5;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(403, 135);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(94, 29);
            btnCalc.TabIndex = 6;
            btnCalc.Text = "Обчислити";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(85, 139);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(75, 20);
            lblResult.TabIndex = 7;
            lblResult.Text = "Результат";
            lblResult.Click += lblResult_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Controls.Add(tabPage6);
            tabControl1.Controls.Add(tabPage7);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(776, 426);
            tabControl1.TabIndex = 8;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(tbB);
            tabPage1.Controls.Add(lblResult);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(btnCalc);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(tbC);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(tbA);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(768, 393);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Формула";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(textBox6);
            tabPage2.Controls.Add(textBox5);
            tabPage2.Controls.Add(textBox4);
            tabPage2.Controls.Add(textBox3);
            tabPage2.Controls.Add(textBox2);
            tabPage2.Controls.Add(textBox1);
            tabPage2.Controls.Add(label4);
            tabPage2.Controls.Add(btnTime);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(768, 393);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Годинник";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(209, 38);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(125, 27);
            textBox6.TabIndex = 13;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(340, 38);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(125, 27);
            textBox5.TabIndex = 12;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(78, 71);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(125, 27);
            textBox4.TabIndex = 11;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(209, 71);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 10;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(340, 71);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 9;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(78, 38);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(206, 232);
            label4.Name = "label4";
            label4.Size = new Size(75, 20);
            label4.TabIndex = 7;
            label4.Text = "Результат";
            // 
            // btnTime
            // 
            btnTime.Location = new Point(496, 228);
            btnTime.Name = "btnTime";
            btnTime.Size = new Size(94, 29);
            btnTime.TabIndex = 6;
            btnTime.Text = "Обчислити";
            btnTime.UseVisualStyleBackColor = true;
            btnTime.Click += btnTime_Click;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(lblT3);
            tabPage3.Controls.Add(tbNum);
            tabPage3.Controls.Add(btnT3);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(768, 393);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Сума цифр";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // lblT3
            // 
            lblT3.AutoSize = true;
            lblT3.Location = new Point(6, 46);
            lblT3.Name = "lblT3";
            lblT3.Size = new Size(75, 20);
            lblT3.TabIndex = 2;
            lblT3.Text = "Результат";
            // 
            // tbNum
            // 
            tbNum.Location = new Point(6, 6);
            tbNum.Name = "tbNum";
            tbNum.Size = new Size(125, 27);
            tbNum.TabIndex = 1;
            // 
            // btnT3
            // 
            btnT3.Location = new Point(136, 42);
            btnT3.Name = "btnT3";
            btnT3.Size = new Size(115, 29);
            btnT3.TabIndex = 0;
            btnT3.Text = "Перевірити";
            btnT3.UseVisualStyleBackColor = true;
            btnT3.Click += button1_Click;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(tbDay);
            tabPage4.Controls.Add(lblT4);
            tabPage4.Controls.Add(btnT4);
            tabPage4.Location = new Point(4, 29);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(768, 393);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "День року";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // tbDay
            // 
            tbDay.Location = new Point(6, 6);
            tbDay.Name = "tbDay";
            tbDay.Size = new Size(125, 27);
            tbDay.TabIndex = 2;
            // 
            // lblT4
            // 
            lblT4.AutoSize = true;
            lblT4.Location = new Point(6, 45);
            lblT4.Name = "lblT4";
            lblT4.Size = new Size(75, 20);
            lblT4.TabIndex = 1;
            lblT4.Text = "Результат";
            // 
            // btnT4
            // 
            btnT4.Location = new Point(155, 45);
            btnT4.Name = "btnT4";
            btnT4.Size = new Size(94, 29);
            btnT4.TabIndex = 0;
            btnT4.Text = "Обчислити";
            btnT4.UseVisualStyleBackColor = true;
            btnT4.Click += btnT4_Click;
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(tbN);
            tabPage5.Controls.Add(lblT5);
            tabPage5.Controls.Add(btnT5);
            tabPage5.Location = new Point(4, 29);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3);
            tabPage5.Size = new Size(768, 393);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Унікальні цифри";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // tbN
            // 
            tbN.Location = new Point(6, 6);
            tbN.Name = "tbN";
            tbN.Size = new Size(125, 27);
            tbN.TabIndex = 2;
            // 
            // lblT5
            // 
            lblT5.AutoSize = true;
            lblT5.Location = new Point(6, 43);
            lblT5.Name = "lblT5";
            lblT5.Size = new Size(75, 20);
            lblT5.TabIndex = 1;
            lblT5.Text = "Результат";
            // 
            // btnT5
            // 
            btnT5.Location = new Point(164, 43);
            btnT5.Name = "btnT5";
            btnT5.Size = new Size(108, 29);
            btnT5.TabIndex = 0;
            btnT5.Text = "Перевірити";
            btnT5.UseVisualStyleBackColor = true;
            btnT5.Click += btnT5_Click;
            // 
            // tabPage6
            // 
            tabPage6.Controls.Add(tbArr);
            tabPage6.Controls.Add(lblT6);
            tabPage6.Controls.Add(btnT6);
            tabPage6.Location = new Point(4, 29);
            tabPage6.Name = "tabPage6";
            tabPage6.Padding = new Padding(3);
            tabPage6.Size = new Size(768, 393);
            tabPage6.TabIndex = 5;
            tabPage6.Text = "Реверс масиву";
            tabPage6.UseVisualStyleBackColor = true;
            // 
            // tbArr
            // 
            tbArr.Location = new Point(6, 6);
            tbArr.Name = "tbArr";
            tbArr.Size = new Size(125, 27);
            tbArr.TabIndex = 2;
            // 
            // lblT6
            // 
            lblT6.AutoSize = true;
            lblT6.Location = new Point(6, 45);
            lblT6.Name = "lblT6";
            lblT6.Size = new Size(75, 20);
            lblT6.TabIndex = 1;
            lblT6.Text = "Результат";
            // 
            // btnT6
            // 
            btnT6.Location = new Point(158, 45);
            btnT6.Name = "btnT6";
            btnT6.Size = new Size(111, 29);
            btnT6.TabIndex = 0;
            btnT6.Text = "Переставити";
            btnT6.UseVisualStyleBackColor = true;
            btnT6.Click += btnT6_Click;
            // 
            // tabPage7
            // 
            tabPage7.Controls.Add(tbText);
            tabPage7.Controls.Add(lblT7);
            tabPage7.Controls.Add(btnT7);
            tabPage7.Location = new Point(4, 29);
            tabPage7.Name = "tabPage7";
            tabPage7.Padding = new Padding(3);
            tabPage7.Size = new Size(768, 393);
            tabPage7.TabIndex = 6;
            tabPage7.Text = "Кількість слів";
            tabPage7.UseVisualStyleBackColor = true;
            // 
            // tbText
            // 
            tbText.Location = new Point(6, 6);
            tbText.Name = "tbText";
            tbText.Size = new Size(236, 27);
            tbText.TabIndex = 2;
            // 
            // lblT7
            // 
            lblT7.AutoSize = true;
            lblT7.Location = new Point(6, 46);
            lblT7.Name = "lblT7";
            lblT7.Size = new Size(75, 20);
            lblT7.TabIndex = 1;
            lblT7.Text = "Результат";
            // 
            // btnT7
            // 
            btnT7.Location = new Point(148, 42);
            btnT7.Name = "btnT7";
            btnT7.Size = new Size(94, 29);
            btnT7.TabIndex = 0;
            btnT7.Text = "Обчислити";
            btnT7.UseVisualStyleBackColor = true;
            btnT7.Click += btnT7_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Лабораторна робота";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            tabPage6.ResumeLayout(false);
            tabPage6.PerformLayout();
            tabPage7.ResumeLayout(false);
            tabPage7.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox tbA;
        private TextBox tbB;
        private TextBox tbC;
        private Button btnCalc;
        private Label lblResult;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TabPage tabPage5;
        private TabPage tabPage6;
        private TabPage tabPage7;
        private TextBox t;
        private Label label4;
        private Button btnTime;
        private TextBox textBox6;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label lblT3;
        private TextBox tbNum;
        private Button btnT3;
        private TextBox tbDay;
        private Label lblT4;
        private Button btnT4;
        private TextBox tbN;
        private Label lblT5;
        private Button btnT5;
        private TextBox tbArr;
        private Label lblT6;
        private Button btnT6;
        private TextBox tbText;
        private Label lblT7;
        private Button btnT7;
    }
}
