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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formMain_MSV));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            dataGridViewBooks_MSV = new DataGridView();
            columnTitle_MSV = new DataGridViewTextBoxColumn();
            columnAuthor_MSV = new DataGridViewTextBoxColumn();
            columnYear_MSV = new DataGridViewTextBoxColumn();
            textBoxTitle_MSV = new TextBox();
            textBoxAuthor_MSV = new TextBox();
            textBoxYear_MSV = new TextBox();
            labelTitle_MSV = new Label();
            labelAuthor_MSV = new Label();
            labelYear_MSV = new Label();
            groupBox1 = new GroupBox();
            buttonAddBook_MSV = new Button();
            buttonSaveBooks_MSV = new Button();
            saveFileDialogBooks_MSV = new SaveFileDialog();
            buttonLoadBooks_MSV = new Button();
            openFileDialogBooks_MSV = new OpenFileDialog();
            textBoxSearch_MSV = new TextBox();
            label1 = new Label();
            menuStripMain_MSV = new MenuStrip();
            menuItemFile_MSV = new ToolStripMenuItem();
            menuItemLoadBooks_MSV = new ToolStripMenuItem();
            menuItemSaveBooks_MSV = new ToolStripMenuItem();
            menuItemExit_MSV = new ToolStripMenuItem();
            menuItemHelp_MSV = new ToolStripMenuItem();
            menuItemAbout_MSV = new ToolStripMenuItem();
            menuItemUserGuide_MSV = new ToolStripMenuItem();
            toolStripMain_MSV = new ToolStrip();
            toolStripButtonLoadBooks_MSV = new ToolStripButton();
            toolStripButtonSaveBooks_MSV = new ToolStripButton();
            buttonStatistics_MSV = new Button();
            panelChart_MSV = new Panel();
            chartBooks_MSV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_MSV).BeginInit();
            groupBox1.SuspendLayout();
            menuStripMain_MSV.SuspendLayout();
            toolStripMain_MSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartBooks_MSV).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewBooks_MSV
            // 
            dataGridViewBooks_MSV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBooks_MSV.Columns.AddRange(new DataGridViewColumn[] { columnTitle_MSV, columnAuthor_MSV, columnYear_MSV });
            dataGridViewBooks_MSV.Location = new Point(18, 359);
            dataGridViewBooks_MSV.Name = "dataGridViewBooks_MSV";
            dataGridViewBooks_MSV.Size = new Size(349, 232);
            dataGridViewBooks_MSV.TabIndex = 0;
            dataGridViewBooks_MSV.CellContentClick += dataGridViewBooks_MSV_CellContentClick_1;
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
            // textBoxTitle_MSV
            // 
            textBoxTitle_MSV.Location = new Point(6, 52);
            textBoxTitle_MSV.Name = "textBoxTitle_MSV";
            textBoxTitle_MSV.Size = new Size(100, 23);
            textBoxTitle_MSV.TabIndex = 1;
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
            textBoxYear_MSV.Location = new Point(280, 52);
            textBoxYear_MSV.Name = "textBoxYear_MSV";
            textBoxYear_MSV.Size = new Size(100, 23);
            textBoxYear_MSV.TabIndex = 3;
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
            groupBox1.Controls.Add(textBoxYear_MSV);
            groupBox1.Controls.Add(labelAuthor_MSV);
            groupBox1.Controls.Add(textBoxAuthor_MSV);
            groupBox1.Location = new Point(12, 154);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(400, 123);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Добавить книгу";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // buttonAddBook_MSV
            // 
            buttonAddBook_MSV.Location = new Point(6, 96);
            buttonAddBook_MSV.Name = "buttonAddBook_MSV";
            buttonAddBook_MSV.Size = new Size(103, 23);
            buttonAddBook_MSV.TabIndex = 7;
            buttonAddBook_MSV.Text = "Добавить";
            buttonAddBook_MSV.UseVisualStyleBackColor = true;
            buttonAddBook_MSV.Click += buttonAddBook_MSV_Click;
            // 
            // buttonSaveBooks_MSV
            // 
            buttonSaveBooks_MSV.Location = new Point(257, 283);
            buttonSaveBooks_MSV.Name = "buttonSaveBooks_MSV";
            buttonSaveBooks_MSV.Size = new Size(110, 23);
            buttonSaveBooks_MSV.TabIndex = 8;
            buttonSaveBooks_MSV.Text = "Сохранить";
            buttonSaveBooks_MSV.UseVisualStyleBackColor = true;
            buttonSaveBooks_MSV.Click += buttonSaveBooks_MSV_Click;
            // 
            // saveFileDialogBooks_MSV
            // 
            saveFileDialogBooks_MSV.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            // 
            // buttonLoadBooks_MSV
            // 
            buttonLoadBooks_MSV.Location = new Point(168, 283);
            buttonLoadBooks_MSV.Name = "buttonLoadBooks_MSV";
            buttonLoadBooks_MSV.Size = new Size(75, 23);
            buttonLoadBooks_MSV.TabIndex = 9;
            buttonLoadBooks_MSV.Text = "Загрузить";
            buttonLoadBooks_MSV.UseVisualStyleBackColor = true;
            buttonLoadBooks_MSV.Click += buttonLoadBooks_MSV_Click;
            // 
            // openFileDialogBooks_MSV
            // 
            openFileDialogBooks_MSV.FileName = "openFileDialog1";
            // 
            // textBoxSearch_MSV
            // 
            textBoxSearch_MSV.Location = new Point(18, 319);
            textBoxSearch_MSV.Name = "textBoxSearch_MSV";
            textBoxSearch_MSV.Size = new Size(116, 23);
            textBoxSearch_MSV.TabIndex = 10;
            textBoxSearch_MSV.TextChanged += textBoxSearch_MSV_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 291);
            label1.Name = "label1";
            label1.Size = new Size(116, 15);
            label1.TabIndex = 11;
            label1.Text = "Поиск по названию";
            // 
            // menuStripMain_MSV
            // 
            menuStripMain_MSV.Items.AddRange(new ToolStripItem[] { menuItemFile_MSV, menuItemHelp_MSV });
            menuStripMain_MSV.Location = new Point(0, 0);
            menuStripMain_MSV.Name = "menuStripMain_MSV";
            menuStripMain_MSV.Size = new Size(800, 24);
            menuStripMain_MSV.TabIndex = 12;
            menuStripMain_MSV.Text = "menuStrip1";
            // 
            // menuItemFile_MSV
            // 
            menuItemFile_MSV.DropDownItems.AddRange(new ToolStripItem[] { menuItemLoadBooks_MSV, menuItemSaveBooks_MSV, menuItemExit_MSV });
            menuItemFile_MSV.Name = "menuItemFile_MSV";
            menuItemFile_MSV.Size = new Size(48, 20);
            menuItemFile_MSV.Text = "Файл";
            // 
            // menuItemLoadBooks_MSV
            // 
            menuItemLoadBooks_MSV.Name = "menuItemLoadBooks_MSV";
            menuItemLoadBooks_MSV.Size = new Size(156, 22);
            menuItemLoadBooks_MSV.Text = "Загрузить CSV";
            menuItemLoadBooks_MSV.Click += menuItemLoadBooks_MSV_Click;
            // 
            // menuItemSaveBooks_MSV
            // 
            menuItemSaveBooks_MSV.Name = "menuItemSaveBooks_MSV";
            menuItemSaveBooks_MSV.Size = new Size(156, 22);
            menuItemSaveBooks_MSV.Text = "Сохранить CSV";
            menuItemSaveBooks_MSV.Click += menuItemSaveBooks_MSV_Click;
            // 
            // menuItemExit_MSV
            // 
            menuItemExit_MSV.Name = "menuItemExit_MSV";
            menuItemExit_MSV.Size = new Size(156, 22);
            menuItemExit_MSV.Text = "Выход";
            menuItemExit_MSV.Click += menuItemExit_MSV_Click;
            // 
            // menuItemHelp_MSV
            // 
            menuItemHelp_MSV.DropDownItems.AddRange(new ToolStripItem[] { menuItemAbout_MSV, menuItemUserGuide_MSV });
            menuItemHelp_MSV.Name = "menuItemHelp_MSV";
            menuItemHelp_MSV.Size = new Size(65, 20);
            menuItemHelp_MSV.Text = "Справка";
            // 
            // menuItemAbout_MSV
            // 
            menuItemAbout_MSV.Name = "menuItemAbout_MSV";
            menuItemAbout_MSV.Size = new Size(221, 22);
            menuItemAbout_MSV.Text = "О программе";
            menuItemAbout_MSV.Click += menuItemAbout_MSV_Click;
            // 
            // menuItemUserGuide_MSV
            // 
            menuItemUserGuide_MSV.Name = "menuItemUserGuide_MSV";
            menuItemUserGuide_MSV.Size = new Size(221, 22);
            menuItemUserGuide_MSV.Text = "Руководство пользователя";
            menuItemUserGuide_MSV.Click += menuItemUserGuide_MSV_Click;
            // 
            // toolStripMain_MSV
            // 
            toolStripMain_MSV.Items.AddRange(new ToolStripItem[] { toolStripButtonLoadBooks_MSV, toolStripButtonSaveBooks_MSV });
            toolStripMain_MSV.Location = new Point(0, 24);
            toolStripMain_MSV.Name = "toolStripMain_MSV";
            toolStripMain_MSV.Size = new Size(800, 25);
            toolStripMain_MSV.TabIndex = 13;
            toolStripMain_MSV.Text = "toolStrip1";
            // 
            // toolStripButtonLoadBooks_MSV
            // 
            toolStripButtonLoadBooks_MSV.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonLoadBooks_MSV.Image = (Image)resources.GetObject("toolStripButtonLoadBooks_MSV.Image");
            toolStripButtonLoadBooks_MSV.ImageTransparentColor = Color.Magenta;
            toolStripButtonLoadBooks_MSV.Name = "toolStripButtonLoadBooks_MSV";
            toolStripButtonLoadBooks_MSV.Size = new Size(65, 22);
            toolStripButtonLoadBooks_MSV.Text = "Загрузить";
            toolStripButtonLoadBooks_MSV.ToolTipText = "Загрузить книги из CSV-файла";
            toolStripButtonLoadBooks_MSV.Click += toolStripButtonLoadBooks_MSV_Click;
            // 
            // toolStripButtonSaveBooks_MSV
            // 
            toolStripButtonSaveBooks_MSV.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonSaveBooks_MSV.Image = (Image)resources.GetObject("toolStripButtonSaveBooks_MSV.Image");
            toolStripButtonSaveBooks_MSV.ImageTransparentColor = Color.Magenta;
            toolStripButtonSaveBooks_MSV.Name = "toolStripButtonSaveBooks_MSV";
            toolStripButtonSaveBooks_MSV.Size = new Size(69, 22);
            toolStripButtonSaveBooks_MSV.Text = "Сохранить";
            toolStripButtonSaveBooks_MSV.ToolTipText = "Сохранить книги в CSV-файл";
            toolStripButtonSaveBooks_MSV.Click += toolStripButtonSaveBooks_MSV_Click;
            // 
            // buttonStatistics_MSV
            // 
            buttonStatistics_MSV.Location = new Point(302, 116);
            buttonStatistics_MSV.Name = "buttonStatistics_MSV";
            buttonStatistics_MSV.Size = new Size(75, 23);
            buttonStatistics_MSV.TabIndex = 14;
            buttonStatistics_MSV.Text = "Статистика";
            buttonStatistics_MSV.UseVisualStyleBackColor = true;
            buttonStatistics_MSV.Click += buttonStatistics_MSV_Click;
            // 
            // panelChart_MSV
            // 
            panelChart_MSV.Location = new Point(388, 358);
            panelChart_MSV.Name = "panelChart_MSV";
            panelChart_MSV.Size = new Size(400, 250);
            panelChart_MSV.TabIndex = 15;
            // 
            // chartBooks_MSV
            // 
            chartArea1.Name = "ChartArea1";
            chartBooks_MSV.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartBooks_MSV.Legends.Add(legend1);
            chartBooks_MSV.Location = new Point(388, 358);
            chartBooks_MSV.Name = "chartBooks_MSV";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartBooks_MSV.Series.Add(series1);
            chartBooks_MSV.Size = new Size(400, 250);
            chartBooks_MSV.TabIndex = 16;
            chartBooks_MSV.Text = "chart1";
            // 
            // formMain_MSV
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 620);
            Controls.Add(chartBooks_MSV);
            Controls.Add(panelChart_MSV);
            Controls.Add(buttonStatistics_MSV);
            Controls.Add(toolStripMain_MSV);
            Controls.Add(label1);
            Controls.Add(textBoxSearch_MSV);
            Controls.Add(buttonLoadBooks_MSV);
            Controls.Add(buttonSaveBooks_MSV);
            Controls.Add(groupBox1);
            Controls.Add(dataGridViewBooks_MSV);
            Controls.Add(menuStripMain_MSV);
            MainMenuStrip = menuStripMain_MSV;
            Name = "formMain_MSV";
            Text = "Библиотека";
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_MSV).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            menuStripMain_MSV.ResumeLayout(false);
            menuStripMain_MSV.PerformLayout();
            toolStripMain_MSV.ResumeLayout(false);
            toolStripMain_MSV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartBooks_MSV).EndInit();
            ResumeLayout(false);
            PerformLayout();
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
        private Button buttonSaveBooks_MSV;
        private SaveFileDialog saveFileDialogBooks_MSV;
        private Button buttonLoadBooks_MSV;
        private OpenFileDialog openFileDialogBooks_MSV;
        private TextBox textBoxSearch_MSV;
        private Label label1;
        private MenuStrip menuStripMain_MSV;
        private ToolStripMenuItem menuItemFile_MSV;
        private ToolStripMenuItem menuItemLoadBooks_MSV;
        private ToolStripMenuItem menuItemSaveBooks_MSV;
        private ToolStripMenuItem menuItemExit_MSV;
        private ToolStripMenuItem menuItemHelp_MSV;
        private ToolStripMenuItem menuItemAbout_MSV;
        private ToolStripMenuItem menuItemUserGuide_MSV;
        private ToolStrip toolStripMain_MSV;
        private ToolStripButton toolStripButtonLoadBooks_MSV;
        private ToolStripButton toolStripButtonSaveBooks_MSV;
        private Button buttonStatistics_MSV;
        private Panel panelChart_MSV;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBooks_MSV;
    }
}
