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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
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
            groupBoxAddBook_MSV = new GroupBox();
            buttonAddBook_MSV = new Button();
            buttonSaveBooks_MSV = new Button();
            saveFileDialogBooks_MSV = new SaveFileDialog();
            buttonLoadBooks_MSV = new Button();
            openFileDialogBooks_MSV = new OpenFileDialog();
            textBoxSearch_MSV = new TextBox();
            labelSearchTitle_MSV = new Label();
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
            chartBooks_MSV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            toolTipMain_MSV = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_MSV).BeginInit();
            groupBoxAddBook_MSV.SuspendLayout();
            menuStripMain_MSV.SuspendLayout();
            toolStripMain_MSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartBooks_MSV).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewBooks_MSV
            // 
            dataGridViewBooks_MSV.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dataGridViewBooks_MSV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewBooks_MSV.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.Navy;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewBooks_MSV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewBooks_MSV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBooks_MSV.Columns.AddRange(new DataGridViewColumn[] { columnTitle_MSV, columnAuthor_MSV, columnYear_MSV });
            dataGridViewBooks_MSV.EnableHeadersVisualStyles = false;
            dataGridViewBooks_MSV.Location = new Point(12, 195);
            dataGridViewBooks_MSV.Name = "dataGridViewBooks_MSV";
            dataGridViewBooks_MSV.Size = new Size(380, 410);
            dataGridViewBooks_MSV.TabIndex = 0;
            dataGridViewBooks_MSV.CellContentClick += dataGridViewBooks_MSV_CellContentClick_1;
            // 
            // columnTitle_MSV
            // 
            columnTitle_MSV.FillWeight = 150F;
            columnTitle_MSV.HeaderText = "Название";
            columnTitle_MSV.Name = "columnTitle_MSV";
            // 
            // columnAuthor_MSV
            // 
            columnAuthor_MSV.FillWeight = 110F;
            columnAuthor_MSV.HeaderText = "Автор";
            columnAuthor_MSV.Name = "columnAuthor_MSV";
            // 
            // columnYear_MSV
            // 
            columnYear_MSV.FillWeight = 40F;
            columnYear_MSV.HeaderText = "Год";
            columnYear_MSV.Name = "columnYear_MSV";
            // 
            // textBoxTitle_MSV
            // 
            textBoxTitle_MSV.Location = new Point(78, 44);
            textBoxTitle_MSV.Name = "textBoxTitle_MSV";
            textBoxTitle_MSV.Size = new Size(165, 23);
            textBoxTitle_MSV.TabIndex = 1;
            toolTipMain_MSV.SetToolTip(textBoxTitle_MSV, "Введите название книги");
            // 
            // textBoxAuthor_MSV
            // 
            textBoxAuthor_MSV.Location = new Point(300, 44);
            textBoxAuthor_MSV.Name = "textBoxAuthor_MSV";
            textBoxAuthor_MSV.Size = new Size(165, 23);
            textBoxAuthor_MSV.TabIndex = 2;
            toolTipMain_MSV.SetToolTip(textBoxAuthor_MSV, "Введите имя автора");
            // 
            // textBoxYear_MSV
            // 
            textBoxYear_MSV.Location = new Point(510, 44);
            textBoxYear_MSV.Name = "textBoxYear_MSV";
            textBoxYear_MSV.Size = new Size(68, 23);
            textBoxYear_MSV.TabIndex = 3;
            toolTipMain_MSV.SetToolTip(textBoxYear_MSV, "Введите год издания");
            // 
            // labelTitle_MSV
            // 
            labelTitle_MSV.AutoSize = true;
            labelTitle_MSV.Location = new Point(12, 48);
            labelTitle_MSV.Name = "labelTitle_MSV";
            labelTitle_MSV.Size = new Size(59, 15);
            labelTitle_MSV.TabIndex = 4;
            labelTitle_MSV.Text = "Название";
            // 
            // labelAuthor_MSV
            // 
            labelAuthor_MSV.AutoSize = true;
            labelAuthor_MSV.Location = new Point(255, 48);
            labelAuthor_MSV.Name = "labelAuthor_MSV";
            labelAuthor_MSV.Size = new Size(40, 15);
            labelAuthor_MSV.TabIndex = 5;
            labelAuthor_MSV.Text = "Автор";
            // 
            // labelYear_MSV
            // 
            labelYear_MSV.AutoSize = true;
            labelYear_MSV.Location = new Point(478, 48);
            labelYear_MSV.Name = "labelYear_MSV";
            labelYear_MSV.Size = new Size(26, 15);
            labelYear_MSV.TabIndex = 6;
            labelYear_MSV.Text = "Год";
            // 
            // groupBoxAddBook_MSV
            // 
            groupBoxAddBook_MSV.Controls.Add(buttonAddBook_MSV);
            groupBoxAddBook_MSV.Controls.Add(labelTitle_MSV);
            groupBoxAddBook_MSV.Controls.Add(labelYear_MSV);
            groupBoxAddBook_MSV.Controls.Add(textBoxTitle_MSV);
            groupBoxAddBook_MSV.Controls.Add(textBoxYear_MSV);
            groupBoxAddBook_MSV.Controls.Add(labelAuthor_MSV);
            groupBoxAddBook_MSV.Controls.Add(textBoxAuthor_MSV);
            groupBoxAddBook_MSV.Location = new Point(12, 60);
            groupBoxAddBook_MSV.Name = "groupBoxAddBook_MSV";
            groupBoxAddBook_MSV.Size = new Size(776, 85);
            groupBoxAddBook_MSV.TabIndex = 7;
            groupBoxAddBook_MSV.TabStop = false;
            groupBoxAddBook_MSV.Text = "Добавить книгу";
            groupBoxAddBook_MSV.Enter += groupBox1_Enter;
            // 
            // buttonAddBook_MSV
            // 
            buttonAddBook_MSV.Location = new Point(594, 43);
            buttonAddBook_MSV.Name = "buttonAddBook_MSV";
            buttonAddBook_MSV.Size = new Size(160, 28);
            buttonAddBook_MSV.TabIndex = 7;
            buttonAddBook_MSV.Text = "Добавить";
            toolTipMain_MSV.SetToolTip(buttonAddBook_MSV, "Добавить книгу в таблицу");
            buttonAddBook_MSV.UseVisualStyleBackColor = true;
            buttonAddBook_MSV.Click += buttonAddBook_MSV_Click;
            // 
            // buttonSaveBooks_MSV
            // 
            buttonSaveBooks_MSV.Location = new Point(455, 155);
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
            buttonLoadBooks_MSV.Location = new Point(370, 155);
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
            textBoxSearch_MSV.Location = new Point(145, 156);
            textBoxSearch_MSV.Name = "textBoxSearch_MSV";
            textBoxSearch_MSV.Size = new Size(210, 23);
            textBoxSearch_MSV.TabIndex = 10;
            toolTipMain_MSV.SetToolTip(textBoxSearch_MSV, "Введите часть названия для поиска");
            textBoxSearch_MSV.TextChanged += textBoxSearch_MSV_TextChanged;
            // 
            // labelSearchTitle_MSV
            // 
            labelSearchTitle_MSV.AutoSize = true;
            labelSearchTitle_MSV.Location = new Point(18, 160);
            labelSearchTitle_MSV.Name = "labelSearchTitle_MSV";
            labelSearchTitle_MSV.Size = new Size(116, 15);
            labelSearchTitle_MSV.TabIndex = 11;
            labelSearchTitle_MSV.Text = "Поиск по названию";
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
            buttonStatistics_MSV.Location = new Point(650, 155);
            buttonStatistics_MSV.Name = "buttonStatistics_MSV";
            buttonStatistics_MSV.Size = new Size(82, 23);
            buttonStatistics_MSV.TabIndex = 14;
            buttonStatistics_MSV.Text = "Статистика";
            toolTipMain_MSV.SetToolTip(buttonStatistics_MSV, "Показать статистику по книгам");
            buttonStatistics_MSV.UseVisualStyleBackColor = true;
            buttonStatistics_MSV.Click += buttonStatistics_MSV_Click;
            // 
            // chartBooks_MSV
            // 
            chartBooks_MSV.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartArea1.Name = "ChartArea1";
            chartBooks_MSV.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartBooks_MSV.Legends.Add(legend1);
            chartBooks_MSV.Location = new Point(408, 195);
            chartBooks_MSV.Name = "chartBooks_MSV";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartBooks_MSV.Series.Add(series1);
            chartBooks_MSV.Size = new Size(380, 410);
            chartBooks_MSV.TabIndex = 16;
            chartBooks_MSV.Text = "chart1";
            // 
            // formMain_MSV
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 620);
            Controls.Add(chartBooks_MSV);
            Controls.Add(buttonStatistics_MSV);
            Controls.Add(toolStripMain_MSV);
            Controls.Add(labelSearchTitle_MSV);
            Controls.Add(textBoxSearch_MSV);
            Controls.Add(buttonLoadBooks_MSV);
            Controls.Add(buttonSaveBooks_MSV);
            Controls.Add(groupBoxAddBook_MSV);
            Controls.Add(dataGridViewBooks_MSV);
            Controls.Add(menuStripMain_MSV);
            MainMenuStrip = menuStripMain_MSV;
            Name = "formMain_MSV";
            Text = "Библиотека";
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_MSV).EndInit();
            groupBoxAddBook_MSV.ResumeLayout(false);
            groupBoxAddBook_MSV.PerformLayout();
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
        private Label labelTitle_MSV;
        private TextBox textBoxAuthor_MSV;
        private TextBox textBoxYear_MSV;
        private Label labelYear_MSV;
        private GroupBox groupBoxAddBook_MSV;
        private Button buttonAddBook_MSV;
        private Button buttonSaveBooks_MSV;
        private SaveFileDialog saveFileDialogBooks_MSV;
        private Button buttonLoadBooks_MSV;
        private OpenFileDialog openFileDialogBooks_MSV;
        private TextBox textBoxSearch_MSV;
        private Label labelSearchTitle_MSV;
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
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBooks_MSV;
        private DataGridViewTextBoxColumn columnTitle_MSV;
        private DataGridViewTextBoxColumn columnAuthor_MSV;
        private DataGridViewTextBoxColumn columnYear_MSV;
        private ToolTip toolTipMain_MSV;
    }
}
