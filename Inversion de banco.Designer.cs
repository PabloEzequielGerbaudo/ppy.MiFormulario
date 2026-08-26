namespace ppy.MiFormulario
{
    partial class Inversion_de_banco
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            checkedListBox1 = new CheckedListBox();
            textBox5 = new TextBox();
            btncalcular = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Enabled = false;
            textBox1.Location = new Point(180, 12);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ShortcutsEnabled = false;
            textBox1.Size = new Size(258, 38);
            textBox1.TabIndex = 0;
            textBox1.Tag = "";
            textBox1.Text = "                                                                       \r\n                       Formato de inversión:";
            textBox1.WordWrap = false;
            // 
            // textBox2
            // 
            textBox2.Enabled = false;
            textBox2.Location = new Point(146, 103);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(56, 23);
            textBox2.TabIndex = 1;
            textBox2.Text = "Importe:";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(226, 103);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(212, 23);
            textBox3.TabIndex = 2;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(226, 144);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(59, 23);
            textBox4.TabIndex = 3;
            // 
            // checkedListBox1
            // 
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Items.AddRange(new object[] { "1. Mes.", "2. Meses.", "3. Meses.", "4. Meses.", "5. Meses.", "6. Meses.", "7. Meses.", "8. Meses.", "9. Meses.", "10. Meses.", "11. Meses.", "12. Meses.", "+ 1 año." });
            checkedListBox1.Location = new Point(226, 187);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(214, 22);
            checkedListBox1.TabIndex = 4;
            checkedListBox1.SelectedIndexChanged += checkedListBox1_SelectedIndexChanged;
            // 
            // textBox5
            // 
            textBox5.Enabled = false;
            textBox5.Location = new Point(135, 144);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(67, 23);
            textBox5.TabIndex = 5;
            textBox5.Text = "Porcentaje:";
            // 
            // btncalcular
            // 
            btncalcular.Location = new Point(262, 244);
            btncalcular.Name = "btncalcular";
            btncalcular.Size = new Size(142, 41);
            btncalcular.TabIndex = 6;
            btncalcular.Text = "Simular inversion";
            btncalcular.UseVisualStyleBackColor = true;
            // 
            // Inversion_de_banco
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(800, 450);
            Controls.Add(btncalcular);
            Controls.Add(textBox5);
            Controls.Add(checkedListBox1);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Inversion_de_banco";
            Text = "Inversion_de_banco";
            Load += Inversion_de_banco_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private CheckedListBox checkedListBox1;
        private TextBox textBox5;
        private Button btncalcular;
    }
}