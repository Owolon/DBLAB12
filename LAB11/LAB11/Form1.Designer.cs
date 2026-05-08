namespace LAB11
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
            panel1 = new Panel();
            button2 = new Button();
            button1 = new Button();
            txtCategoryFilter = new TextBox();
            label1 = new Label();
            label2 = new Label();
            DataTable = new DataGridView();
            label3 = new Label();
            cmbReports = new ComboBox();
            button3 = new Button();
            button4 = new Button();
            panel2 = new Panel();
            button5 = new Button();
            textBox1 = new TextBox();
            label4 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataTable).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Peru;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(txtCategoryFilter);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(12, 105);
            panel1.Name = "panel1";
            panel1.Size = new Size(818, 72);
            panel1.TabIndex = 0;
            // 
            // button2
            // 
            button2.BackColor = Color.DarkSlateBlue;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button2.ForeColor = SystemColors.Control;
            button2.Location = new Point(644, 31);
            button2.Name = "button2";
            button2.Size = new Size(147, 29);
            button2.TabIndex = 4;
            button2.Text = "Сбросить";
            button2.UseVisualStyleBackColor = false;
            button2.Click += btnReset_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkSlateBlue;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.ForeColor = SystemColors.Control;
            button1.Location = new Point(491, 31);
            button1.Name = "button1";
            button1.Size = new Size(147, 29);
            button1.TabIndex = 3;
            button1.Text = "Поиск";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnFilter_Click;
            // 
            // txtCategoryFilter
            // 
            txtCategoryFilter.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtCategoryFilter.Location = new Point(128, 31);
            txtCategoryFilter.Name = "txtCategoryFilter";
            txtCategoryFilter.Size = new Size(357, 29);
            txtCategoryFilter.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(128, 3);
            label1.Name = "label1";
            label1.Size = new Size(115, 25);
            label1.TabIndex = 0;
            label1.Text = "🔍 Фильтры";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.Location = new Point(4, 32);
            label2.Name = "label2";
            label2.Size = new Size(118, 25);
            label2.TabIndex = 1;
            label2.Text = "Категория :";
            // 
            // DataTable
            // 
            DataTable.AllowUserToAddRows = false;
            DataTable.BackgroundColor = Color.FromArgb(230, 182, 132);
            DataTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataTable.GridColor = Color.SaddleBrown;
            DataTable.Location = new Point(12, 191);
            DataTable.Name = "DataTable";
            DataTable.ReadOnly = true;
            DataTable.Size = new Size(818, 374);
            DataTable.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Peru;
            label3.BorderStyle = BorderStyle.FixedSingle;
            label3.FlatStyle = FlatStyle.System;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.Location = new Point(0, 16);
            label3.Name = "label3";
            label3.Size = new Size(172, 27);
            label3.TabIndex = 5;
            label3.Text = "Выберите отчёт :";
            // 
            // cmbReports
            // 
            cmbReports.FlatStyle = FlatStyle.Popup;
            cmbReports.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            cmbReports.FormattingEnabled = true;
            cmbReports.Items.AddRange(new object[] { "1. Товары с производителями", "2. Клиенты и их заказы", "3. Детали заказов", "4. Сумма покупок по клиентам", "5. Продажи по категориям" });
            cmbReports.Location = new Point(178, 16);
            cmbReports.Name = "cmbReports";
            cmbReports.RightToLeft = RightToLeft.No;
            cmbReports.Size = new Size(327, 29);
            cmbReports.TabIndex = 6;
            cmbReports.Text = "Выберите значение";
            // 
            // button3
            // 
            button3.BackColor = Color.DarkSlateBlue;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button3.ForeColor = SystemColors.Control;
            button3.Location = new Point(511, 16);
            button3.Name = "button3";
            button3.Size = new Size(139, 29);
            button3.TabIndex = 5;
            button3.Text = "Показать";
            button3.UseVisualStyleBackColor = false;
            button3.Click += btnShowReport_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.DarkSlateBlue;
            button4.FlatStyle = FlatStyle.Popup;
            button4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button4.ForeColor = SystemColors.Control;
            button4.Location = new Point(656, 16);
            button4.Name = "button4";
            button4.Size = new Size(148, 29);
            button4.TabIndex = 7;
            button4.Text = "📎 ЭКСПОРТ Excel";
            button4.UseVisualStyleBackColor = false;
            button4.Click += btnExport_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Peru;
            panel2.Controls.Add(label4);
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(cmbReports);
            panel2.Location = new Point(12, 11);
            panel2.Name = "panel2";
            panel2.Size = new Size(818, 88);
            panel2.TabIndex = 8;
            // 
            // button5
            // 
            button5.BackColor = Color.DarkSlateBlue;
            button5.FlatStyle = FlatStyle.Popup;
            button5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button5.ForeColor = SystemColors.Control;
            button5.Location = new Point(511, 50);
            button5.Name = "button5";
            button5.Size = new Size(293, 29);
            button5.TabIndex = 8;
            button5.Text = "📎 ЭКСПОРТ Word";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBox1.Location = new Point(178, 51);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(327, 29);
            textBox1.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Peru;
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.FlatStyle = FlatStyle.System;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label4.Location = new Point(116, 50);
            label4.Name = "label4";
            label4.Size = new Size(56, 27);
            label4.TabIndex = 9;
            label4.Text = "Год :";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Sienna;
            ClientSize = new Size(842, 585);
            Controls.Add(DataTable);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "Form1";
            Text = "Компьютерный магазин";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataTable).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView DataTable;
        private Button button2;
        private Button button1;
        private TextBox txtCategoryFilter;
        private Label label2;
        private Label label1;
        private Label label3;
        private ComboBox cmbReports;
        private Button button3;
        private Button button4;
        private Panel panel2;
        private Button button5;
        private Label label4;
        private TextBox textBox1;
    }
}
