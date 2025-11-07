namespace aulaMenuN1
{
    partial class cadastroFuncionario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            maskedTextBox1 = new MaskedTextBox();
            maskedTextBox2 = new MaskedTextBox();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox6 = new TextBox();
            maskedTextBox3 = new MaskedTextBox();
            comboBox1 = new ComboBox();
            button1 = new Button();
            label5 = new Label();
            maskedTextBox4 = new MaskedTextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(226, 34);
            label1.Name = "label1";
            label1.Size = new Size(373, 41);
            label1.TabIndex = 0;
            label1.Text = "Cadastro de Funcionários";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 102);
            label2.Name = "label2";
            label2.Size = new Size(81, 31);
            label2.TabIndex = 1;
            label2.Text = "Nome:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(396, 343);
            label3.Name = "label3";
            label3.Size = new Size(227, 31);
            label3.TabIndex = 2;
            label3.Text = "Data de Nascimento:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 146);
            label4.Name = "label4";
            label4.Size = new Size(75, 31);
            label4.TabIndex = 3;
            label4.Text = "Email:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(30, 191);
            label6.Name = "label6";
            label6.Size = new Size(114, 31);
            label6.TabIndex = 5;
            label6.Text = "Endereço:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(30, 292);
            label7.Name = "label7";
            label7.Size = new Size(58, 31);
            label7.TabIndex = 6;
            label7.Text = "CEP:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(485, 240);
            label8.Name = "label8";
            label8.Size = new Size(91, 31);
            label8.TabIndex = 7;
            label8.Text = "Cidade:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(583, 287);
            label9.Name = "label9";
            label9.Size = new Size(88, 31);
            label9.TabIndex = 8;
            label9.Text = "Estado:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(301, 292);
            label10.Name = "label10";
            label10.Size = new Size(104, 31);
            label10.TabIndex = 9;
            label10.Text = "Telefone:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(30, 240);
            label11.Name = "label11";
            label11.Size = new Size(164, 31);
            label11.TabIndex = 10;
            label11.Text = "Complemento:";
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(147, 333);
            maskedTextBox1.Mask = "000,000,000-00";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(143, 38);
            maskedTextBox1.TabIndex = 11;
            // 
            // maskedTextBox2
            // 
            maskedTextBox2.Location = new Point(635, 340);
            maskedTextBox2.Mask = "00/00/0000";
            maskedTextBox2.Name = "maskedTextBox2";
            maskedTextBox2.Size = new Size(141, 38);
            maskedTextBox2.TabIndex = 12;
            maskedTextBox2.ValidatingType = typeof(DateTime);
            // 
            // textBox1
            // 
            textBox1.Location = new Point(147, 102);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(629, 38);
            textBox1.TabIndex = 13;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(147, 146);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(629, 38);
            textBox2.TabIndex = 14;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(147, 191);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(629, 38);
            textBox3.TabIndex = 15;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(147, 236);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(260, 38);
            textBox4.TabIndex = 16;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(582, 240);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(194, 38);
            textBox6.TabIndex = 18;
            // 
            // maskedTextBox3
            // 
            maskedTextBox3.Location = new Point(411, 289);
            maskedTextBox3.Mask = "(99) 00000-0000";
            maskedTextBox3.Name = "maskedTextBox3";
            maskedTextBox3.Size = new Size(166, 38);
            maskedTextBox3.TabIndex = 19;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MT", "MS", "MG", "PA", "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO" });
            comboBox1.Location = new Point(687, 284);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(89, 39);
            comboBox1.TabIndex = 20;
            // 
            // button1
            // 
            button1.Location = new Point(338, 391);
            button1.Name = "button1";
            button1.Size = new Size(149, 56);
            button1.TabIndex = 21;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(30, 340);
            label5.Name = "label5";
            label5.Size = new Size(57, 31);
            label5.TabIndex = 22;
            label5.Text = "CPF:";
            // 
            // maskedTextBox4
            // 
            maskedTextBox4.Location = new Point(147, 289);
            maskedTextBox4.Mask = "00000-00";
            maskedTextBox4.Name = "maskedTextBox4";
            maskedTextBox4.Size = new Size(143, 38);
            maskedTextBox4.TabIndex = 23;
            // 
            // cadastroFuncionario
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(812, 493);
            Controls.Add(maskedTextBox4);
            Controls.Add(label5);
            Controls.Add(button1);
            Controls.Add(comboBox1);
            Controls.Add(maskedTextBox3);
            Controls.Add(textBox6);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(maskedTextBox2);
            Controls.Add(maskedTextBox1);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(5);
            Name = "cadastroFuncionario";
            Text = "Cadastro Funcionarios";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private MaskedTextBox maskedTextBox1;
        private MaskedTextBox maskedTextBox2;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox6;
        private MaskedTextBox maskedTextBox3;
        private ComboBox comboBox1;
        private Button button1;
        private Label label5;
        private MaskedTextBox maskedTextBox4;
    }
}