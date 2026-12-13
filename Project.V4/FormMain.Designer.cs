namespace Project.V4
{
    partial class formMain_MSV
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
            dataGridViewBooks_MSV = new DataGridView();
            textBoxTitle_MSV = new TextBox();
            columnTitle_MSV = new DataGridViewTextBoxColumn();
            columnAuthor_MSV = new DataGridViewTextBoxColumn();
            columnYear_MSV = new DataGridViewTextBoxColumn();
            textBoxAuthor_MSV = new TextBox();
            this.textBoxYear_MSV = new TextBox();
            labelTitle_MSV = new Label();
            labelAuthor_MSV = new Label();
            labelYear_MSV = new Label();
            groupBox1 = new GroupBox();
            buttonAddBook_MSV = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_MSV).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewBooks_MSV
            // 
            dataGridViewBooks_MSV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBooks_MSV.Columns.AddRange(new DataGridViewColumn[] { columnTitle_MSV, columnAuthor_MSV, columnYear_MSV });
            dataGridViewBooks_MSV.Location = new Point(11, 159);
            dataGridViewBooks_MSV.Name = "dataGridViewBooks_MSV";
            dataGridViewBooks_MSV.Size = new Size(777, 232);
            dataGridViewBooks_MSV.TabIndex = 0;
            dataGridViewBooks_MSV.CellContentClick += dataGridViewBooks_MSV_CellContentClick_1;
            // 
            // textBoxTitle_MSV
            // 
            textBoxTitle_MSV.Location = new Point(6, 52);
            textBoxTitle_MSV.Name = "textBoxTitle_MSV";
            textBoxTitle_MSV.Size = new Size(100, 23);
            textBoxTitle_MSV.TabIndex = 1;
            // 
            // columnTitle_MSV
            // 
            columnTitle_MSV.HeaderText = "Название";
            columnTitle_MSV.Name = "columnTitle_MSV";
            // 
            // columnAuthor_MSV
            // 
            columnAuthor_MSV.HeaderText = "Автор";
            columnAuthor_MSV.Name = "columnAuthor_MSV";
            // 
            // columnYear_MSV
            // 
            columnYear_MSV.HeaderText = "Год";
            columnYear_MSV.Name = "columnYear_MSV";
            // 
            // textBoxAuthor_MSV
            // 
            textBoxAuthor_MSV.Location = new Point(144, 52);
            textBoxAuthor_MSV.Name = "textBoxAuthor_MSV";
            textBoxAuthor_MSV.Size = new Size(100, 23);
            textBoxAuthor_MSV.TabIndex = 2;
            // 
            // textBoxYear_MSV
            // 
            this.textBoxYear_MSV.Location = new Point(280, 52);
            this.textBoxYear_MSV.Name = "textBoxYear_MSV";
            this.textBoxYear_MSV.Size = new Size(100, 23);
            this.textBoxYear_MSV.TabIndex = 3;
            // 
            // labelTitle_MSV
            // 
            labelTitle_MSV.AutoSize = true;
            labelTitle_MSV.Location = new Point(6, 19);
            labelTitle_MSV.Name = "labelTitle_MSV";
            labelTitle_MSV.Size = new Size(59, 15);
            labelTitle_MSV.TabIndex = 4;
            labelTitle_MSV.Text = "Название";
            // 
            // labelAuthor_MSV
            // 
            labelAuthor_MSV.AutoSize = true;
            labelAuthor_MSV.Location = new Point(144, 19);
            labelAuthor_MSV.Name = "labelAuthor_MSV";
            labelAuthor_MSV.Size = new Size(40, 15);
            labelAuthor_MSV.TabIndex = 5;
            labelAuthor_MSV.Text = "Автор";
            // 
            // labelYear_MSV
            // 
            labelYear_MSV.AutoSize = true;
            labelYear_MSV.Location = new Point(280, 19);
            labelYear_MSV.Name = "labelYear_MSV";
            labelYear_MSV.Size = new Size(26, 15);
            labelYear_MSV.TabIndex = 6;
            labelYear_MSV.Text = "Год";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(buttonAddBook_MSV);
            groupBox1.Controls.Add(labelTitle_MSV);
            groupBox1.Controls.Add(labelYear_MSV);
            groupBox1.Controls.Add(textBoxTitle_MSV);
            groupBox1.Controls.Add(this.textBoxYear_MSV);
            groupBox1.Controls.Add(labelAuthor_MSV);
            groupBox1.Controls.Add(textBoxAuthor_MSV);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(400, 123);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Добавить книгу";
            // 
            // buttonAddBook_MSV
            // 
            buttonAddBook_MSV.Location = new Point(21, 96);
            buttonAddBook_MSV.Name = "buttonAddBook_MSV";
            buttonAddBook_MSV.Size = new Size(75, 23);
            buttonAddBook_MSV.TabIndex = 7;
            buttonAddBook_MSV.Text = "Добавить";
            buttonAddBook_MSV.UseVisualStyleBackColor = true;
            buttonAddBook_MSV.Click += buttonAddBook_MSV_Click;
            // 
            // formMain_MSV
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(dataGridViewBooks_MSV);
            Name = "formMain_MSV";
            Text = "Библиотека";
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_MSV).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewBooks_MSV;
        private Label labelAuthor_MSV;
        private TextBox textBoxTitle_MSV;
        private DataGridViewTextBoxColumn columnTitle_MSV;
        private DataGridViewTextBoxColumn columnAuthor_MSV;
        private DataGridViewTextBoxColumn columnYear_MSV;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label labelTitle_MSV;
        private TextBox textBoxAuthor_MSV;
        private TextBox textBoxYear_MSV;
        private Label labelYear_MSV;
        private GroupBox groupBox1;
        private Button buttonAddBook_MSV;
    }
}
