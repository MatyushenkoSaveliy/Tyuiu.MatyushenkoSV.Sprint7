namespace Project.V4
{
    public partial class formMain_MSV : Form
    {
        public formMain_MSV()
        {
            InitializeComponent();
        }

        private void dataGridViewBooks_MSV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridViewBooks_MSV_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonAddBook_MSV_Click(object sender, EventArgs e)
        {
            dataGridViewBooks_MSV.Rows.Add(textBoxTitle_MSV.Text, textBoxAuthor_MSV.Text, textBoxYear_MSV.Text);
        }

        private void buttonSaveBooks_MSV_Click(object sender, EventArgs e)
        {
            if (saveFileDialogBooks_MSV.ShowDialog() == DialogResult.OK)
            {
                string[] books = new string[dataGridViewBooks_MSV.Rows.Count - 1];
                for (int i = 0; i < books.Length; i++)
                {
                    books[i] =
                        System.Convert.ToString(dataGridViewBooks_MSV.Rows[i].Cells[0].Value) + ";" +
                        System.Convert.ToString(dataGridViewBooks_MSV.Rows[i].Cells[1].Value) + ";" +
                        System.Convert.ToString(dataGridViewBooks_MSV.Rows[i].Cells[2].Value);
                }
                System.IO.File.WriteAllLines(saveFileDialogBooks_MSV.FileName, books, System.Text.Encoding.UTF8);
            }
        }

        private void buttonLoadBooks_MSV_Click(object sender, EventArgs e)
        {
            if (openFileDialogBooks_MSV.ShowDialog() == DialogResult.OK)
            {
                string[] books = System.IO.File.ReadAllLines(
                    openFileDialogBooks_MSV.FileName,
                    System.Text.Encoding.UTF8);

                dataGridViewBooks_MSV.Rows.Clear();

                for (int i = 0; i < books.Length; i++)
                {
                    string[] parts = books[i].Split(';');
                    dataGridViewBooks_MSV.Rows.Add(parts[0], parts[1], parts[2]);
                }

                panelChart_MSV.Invalidate();
            }
        }

        private void textBoxSearch_MSV_TextChanged(object sender, EventArgs e)
        {
            string searchText = textBoxSearch_MSV.Text.ToLower();
            foreach (DataGridViewRow row in dataGridViewBooks_MSV.Rows)
            {
                if (!row.IsNewRow)
                {
                    string title = System.Convert.ToString(row.Cells[0].Value).ToLower();
                    row.Visible = title.Contains(searchText);
                }
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void menuItemExit_MSV_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void menuItemLoadBooks_MSV_Click(object sender, EventArgs e)
        {
            buttonLoadBooks_MSV_Click(sender, e);
        }

        private void menuItemSaveBooks_MSV_Click(object sender, EventArgs e)
        {
            buttonSaveBooks_MSV_Click(sender, e);
        }


        private void menuItemAbout_MSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Приложение «Библиотека». Каталог книг с поиском и хранением данных в CSV.", "О программе");
        }

        private void menuItemUserGuide_MSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Введите название, автора и год книги, затем нажмите «Добавить». Для поиска введите часть названия. Используйте меню «Файл» для загрузки и сохранения CSV.", "Руководство пользователя");
        }




        private void toolStripButtonLoadBooks_MSV_Click(object sender, EventArgs e)
        {
            buttonLoadBooks_MSV_Click(sender, e);
        }

        private void toolStripButtonSaveBooks_MSV_Click(object sender, EventArgs e)
        {
            buttonSaveBooks_MSV_Click(sender, e);
        }




        private void buttonStatistics_MSV_Click(object sender, EventArgs e)
        {
            int count = dataGridViewBooks_MSV.Rows.Count - 1;

            if (count == 0)
            {
                MessageBox.Show("В таблице пока нет книг.", "Статистика");
                return;
            }

            int sum = 0;
            int minYear = Convert.ToInt32(dataGridViewBooks_MSV.Rows[0].Cells[2].Value);
            int maxYear = minYear;

            for (int i = 0; i < count; i++)
            {
                int year = Convert.ToInt32(dataGridViewBooks_MSV.Rows[i].Cells[2].Value);

                sum += year;

                if (year < minYear)
                    minYear = year;

                if (year > maxYear)
                    maxYear = year;
            }

            double average = (double)sum / count;

            MessageBox.Show(
                "Количество книг: " + count + "\nСумма годов издания: " + sum + "\nСредний год издания: " + average + "\nСамый ранний год: " + minYear + "\nСамый поздний год: " + maxYear, "Статистика");
        }





        private void panelChart_MSV_Paint(object sender, PaintEventArgs e)
        {
            int count = dataGridViewBooks_MSV.Rows.Count - 1;
            Graphics graphics = e.Graphics;

            graphics.DrawString("Книги по годам", Font, Brushes.Black, 10, 5);
            graphics.DrawString("Всего книг: " + count, Font, Brushes.Black, 10, 25);

            if (count == 0)
            {
                graphics.DrawString("Добавьте книги", Font, Brushes.Gray, 10, 60);
                return;
            }

            int[] years = new int[count];
            int[] bookCounts = new int[count];
            int uniqueCount = 0;

            for (int i = 0; i < count; i++)
            {
                int year = Convert.ToInt32(dataGridViewBooks_MSV.Rows[i].Cells[2].Value);
                int index = -1;

                for (int j = 0; j < uniqueCount; j++)
                {
                    if (years[j] == year)
                        index = j;
                }

                if (index == -1)
                {
                    years[uniqueCount] = year;
                    bookCounts[uniqueCount] = 1;
                    uniqueCount++;
                }
                else
                {
                    bookCounts[index]++;
                }
            }

            int maxCount = bookCounts[0];

            for (int i = 0; i < uniqueCount - 1; i++)
            {
                for (int j = i + 1; j < uniqueCount; j++)
                {
                    if (years[i] > years[j])
                    {
                        int tempYear = years[i];
                        years[i] = years[j];
                        years[j] = tempYear;

                        int tempCount = bookCounts[i];
                        bookCounts[i] = bookCounts[j];
                        bookCounts[j] = tempCount;
                    }
                }
            }

            for (int i = 1; i < uniqueCount; i++)
            {
                if (bookCounts[i] > maxCount)
                    maxCount = bookCounts[i];
            }

            int rowHeight = 180 / uniqueCount;
            int maxBarWidth = panelChart_MSV.Width - 130;

            for (int i = 0; i < uniqueCount; i++)
            {
                int y = 60 + i * rowHeight;
                int barWidth = maxBarWidth * bookCounts[i] / maxCount;

                graphics.DrawString(years[i].ToString(), Font, Brushes.Black, 10, y);
                graphics.FillRectangle(Brushes.Teal, 65, y, barWidth, 18);
                graphics.DrawString(bookCounts[i].ToString(), Font, Brushes.Black, 70 + barWidth, y);
            }
        }
    }
}
