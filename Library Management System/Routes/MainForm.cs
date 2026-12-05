using System.Data;

namespace Library_Management_System
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            ApplyLanguage();
            LoadCategories();
            LoadBooks();
        }

        private bool IsKhmer => languageComboBox.SelectedIndex == 1;

        private void languageComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ApplyLanguage();
            if (IsHandleCreated)
                LoadCategories();
        }

        private void ApplyLanguage()
        {
            bool khmer = IsKhmer;
            SetLanguageFont(khmer);

            Text = khmer ? "បណ្ណាល័យសៀវភៅ" : "Library Books";

            titleTextBox.PlaceholderText = khmer ? "ចំណងជើងសៀវភៅ" : "Title";
            authorTextBox.PlaceholderText = khmer ? "ឈ្មោះអ្នកនិពន្ធ" : "Author";
            categoryTextBox.PlaceholderText = khmer ? "ប្រភេទសៀវភៅ" : "Category";
            quantityTextBox.PlaceholderText = khmer ? "ចំនួនសៀវភៅ" : "Quantity";
            priceTextBox.PlaceholderText = khmer ? "តម្លៃ" : "Price";
            coverPathTextBox.PlaceholderText = khmer ? "ទីតាំងរូបភាពក្របសៀវភៅ (ជាជម្រើស)" : "Book cover path (optional)";

            browseCoverButton.Text = khmer ? "ជ្រើសរើស..." : "Cover...";
            addButton.Text = khmer ? " បន្ថែម" : " Add";
            updateButton.Text = khmer ? " កែប្រែ" : " Update";
            deleteButton.Text = khmer ? " លុប" : " Delete";
            refreshButton.Text = khmer ? " ផ្ទុកឡើងវិញ" : " Refresh";
            clearButton.Text = khmer ? " សម្អាត" : " Clear";

            searchTextBox.PlaceholderText = khmer ? "ស្វែងរកតាមចំណងជើង ឬអ្នកនិពន្ធ..." : "Search title, author...";
            searchButton.Text = khmer ? " ស្វែងរក" : " Search";
            exportButton.Text = khmer ? " នាំចេញ" : " Export";

            statusLabel.Text = khmer ? "កំពុងផ្ទុក..." : "Loading...";
        }

        private void SetLanguageFont(bool khmer)
        {
            string fontName = khmer ? FindKhmerFont() : "Segoe UI";
            Font languageFont = new(fontName, 9F);
            Font = languageFont;
            dataGridView.DefaultCellStyle.Font = languageFont;
            dataGridView.ColumnHeadersDefaultCellStyle.Font = languageFont;
        }

        private static string FindKhmerFont()
        {
            string[] candidates =
            {
                "Noto Sans Khmer", "Noto Sans Khmer UI", "Leelawadee UI",
                "Khmer UI", "Khmer OS System", "Khmer OS", "MoolBoran", "Arial Unicode MS"
            };
            HashSet<string> installedFonts = FontFamily.Families
                .Select(family => family.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            return candidates.FirstOrDefault(installedFonts.Contains) ?? "Segoe UI";
        }

        private void LoadBooks()
        {
            try
            {
                dataGridView.DataSource = Program.database.GetBooks();
                UpdateInventoryCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCategories()
        {
            try
            {
                filterComboBox.Items.Clear();
                filterComboBox.Items.Add(IsKhmer ? "ប្រភេទទាំងអស់" : "All categories");
                foreach (DataRow row in Program.database.GetCategories().Rows)
                    filterComboBox.Items.Add(row["category_id"]?.ToString() ?? string.Empty);
                filterComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateInventoryCount()
        {
            int count = Program.database.GetInventoryCount();
            statusLabel.Text = IsKhmer
                ? $"សៀវភៅសរុប {count} ក្បាល"
                : $"{count} book(s) in inventory.";
        }

        private bool ValidateBookFields()
        {
            string title = titleTextBox.Text.Trim();
            string author = authorTextBox.Text.Trim();
            string category = categoryTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show("Title and author are required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(priceTextBox.Text.Trim(), out decimal price) || price < 0)
            {
                MessageBox.Show("Price must be a non-negative number.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(quantityTextBox.Text.Trim(), out int quantity) || quantity < 0)
            {
                MessageBox.Show("Quantity must be a whole number greater than or equal to zero.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (title.Length > 200 || author.Length > 200 || category.Length > 200)
            {
                MessageBox.Show("Title, author, and category cannot exceed 200 characters.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (coverPathTextBox.Text.Trim().Length > 500)
            {
                MessageBox.Show("Cover path cannot exceed 500 characters.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void addButton_Click(object? sender, EventArgs e)
        {
            if (!ValidateBookFields()) return;
            Program.database.AddBook(titleTextBox.Text.Trim(), authorTextBox.Text.Trim(),
                categoryTextBox.Text.Trim(), int.Parse(quantityTextBox.Text.Trim()),
                decimal.Parse(priceTextBox.Text.Trim()), coverPathTextBox.Text.Trim());
            ClearFields();
            LoadCategories();
            LoadBooks();
        }

        private void updateButton_Click(object? sender, EventArgs e)
        {
            if (!ValidateBookFields() || !TryGetSelectedBookId(out int bookId)) return;
            Program.database.UpdateBook(bookId, titleTextBox.Text.Trim(), authorTextBox.Text.Trim(),
                categoryTextBox.Text.Trim(), int.Parse(quantityTextBox.Text.Trim()),
                decimal.Parse(priceTextBox.Text.Trim()), coverPathTextBox.Text.Trim());
            ClearFields();
            LoadCategories();
            LoadBooks();
        }

        private void deleteButton_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedBookId(out int bookId)) return;
            if (MessageBox.Show("Delete the selected book?", "Confirm delete", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes) return;
            Program.database.DeleteBook(bookId);
            ClearFields();
            LoadCategories();
            LoadBooks();
        }

        private void refreshButton_Click(object? sender, EventArgs e)
        {
            LoadCategories();
            LoadBooks();
        }

        private void clearButton_Click(object? sender, EventArgs e)
        {
            ClearFields();
            searchTextBox.Clear();
            filterComboBox.SelectedIndex = filterComboBox.Items.Count > 0 ? 0 : -1;
            dataGridView.ClearSelection();
        }

        private void searchButton_Click(object? sender, EventArgs e) => SearchBooks();

        private void searchTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SearchBooks();
            }
        }

        private void SearchBooks()
        {
            string searchText = searchTextBox.Text.Trim();
            if (searchText.Length > 200)
            {
                MessageBox.Show("Search text cannot exceed 200 characters.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string category = filterComboBox.SelectedIndex <= 0
                    ? string.Empty
                    : filterComboBox.SelectedItem?.ToString() ?? string.Empty;
                dataGridView.DataSource = Program.database.SearchBooks(searchText, category);
                UpdateInventoryCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void filterComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (IsHandleCreated) SearchBooks();
        }

        private void dataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            if (dataGridView.CurrentRow?.DataBoundItem is not DataRowView row) return;
            titleTextBox.Text = row["title"]?.ToString() ?? string.Empty;
            authorTextBox.Text = row["author"]?.ToString() ?? string.Empty;
            categoryTextBox.Text = row["category_id"]?.ToString() ?? string.Empty;
            quantityTextBox.Text = row["quantity"]?.ToString() ?? "1";
            priceTextBox.Text = row["price"]?.ToString() ?? "0.00";
            coverPathTextBox.Text = row["cover_path"]?.ToString() ?? string.Empty;
            LoadCover(coverPathTextBox.Text);
        }

        private void browseCoverButton_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialog = new()
            {
                Filter = "Image files|*.jpg;*.jpeg;*.png;*.bmp|All files|*.*",
                Title = "Select book cover"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                coverPathTextBox.Text = dialog.FileName;
                LoadCover(dialog.FileName);
            }
        }

        private void LoadCover(string path)
        {
            coverPictureBox.Image?.Dispose();
            coverPictureBox.Image = null;
            if (!File.Exists(path)) return;
            using Image image = Image.FromFile(path);
            coverPictureBox.Image = new Bitmap(image);
        }

        private void exportButton_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog dialog = new()
            {
                Filter = "Excel-compatible CSV|*.csv",
                FileName = "books.csv",
                Title = "Export books"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            DataTable table = dataGridView.DataSource as DataTable ?? Program.database.GetBooks();
            using StreamWriter writer = new(dialog.FileName, false, System.Text.Encoding.UTF8);
            writer.WriteLine(string.Join(",", table.Columns.Cast<DataColumn>().Select(c => Csv(c.ColumnName))));
            foreach (DataRow row in table.Rows)
                writer.WriteLine(string.Join(",", table.Columns.Cast<DataColumn>().Select(c => Csv(row[c]))));
            MessageBox.Show("Books exported successfully.", "Export", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static string Csv(object value)
        {
            string text = value == DBNull.Value ? string.Empty : value.ToString() ?? string.Empty;
            return $"\"{text.Replace("\"", "\"\"")}\"";
        }

        private bool TryGetSelectedBookId(out int bookId)
        {
            bookId = 0;
            if (dataGridView.CurrentRow?.Cells["book_id"].Value is null ||
                !int.TryParse(dataGridView.CurrentRow.Cells["book_id"].Value.ToString(), out bookId))
            {
                MessageBox.Show("Select a book first.", "Selection", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearFields()
        {
            titleTextBox.Clear();
            authorTextBox.Clear();
            categoryTextBox.Clear();
            quantityTextBox.Text = "1";
            priceTextBox.Text = "0.00";
            coverPathTextBox.Clear();
            coverPictureBox.Image?.Dispose();
            coverPictureBox.Image = null;
        }

        public enum ModeWindow
        {
            Add,
            Update
        }

        public void ShowForm(Form form, ModeWindow mode)
        {
            switch(mode)
            {
                case ModeWindow.Add:
                    form.Text = "Add New Item";
                    break;
                case ModeWindow.Update:
                    form.Text = "Update Item";
                    break;
            }
        }
    }
}
