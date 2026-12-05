using FontAwesome.Sharp;

namespace Library_Management_System
{
    partial class MainForm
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
            dataGridView = new DataGridView();
            titleTextBox = new TextBox();
            authorTextBox = new TextBox();
            categoryTextBox = new TextBox();
            quantityTextBox = new TextBox();
            priceTextBox = new TextBox();
            languageComboBox = new ComboBox();
            coverPathTextBox = new TextBox();
            browseCoverButton = new Button();
            searchTextBox = new TextBox();
            filterComboBox = new ComboBox();
            addButton = new IconButton();
            updateButton = new IconButton();
            deleteButton = new IconButton();
            refreshButton = new IconButton();
            clearButton = new IconButton();
            searchButton = new IconButton();
            exportButton = new IconButton();
            coverPictureBox = new PictureBox();
            statusLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // dataGridView
            // 
            dataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeight = 29;
            dataGridView.Location = new Point(20, 185);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(720, 430);
            dataGridView.TabIndex = 0;
            dataGridView.SelectionChanged += dataGridView_SelectionChanged;
            // 
            // titleTextBox
            // 
            titleTextBox.Location = new Point(20, 20);
            titleTextBox.Name = "titleTextBox";
            titleTextBox.PlaceholderText = "Title";
            titleTextBox.Size = new Size(170, 27);
            titleTextBox.TabIndex = 1;
            // 
            // authorTextBox
            // 
            authorTextBox.Location = new Point(200, 20);
            authorTextBox.Name = "authorTextBox";
            authorTextBox.PlaceholderText = "Author";
            authorTextBox.Size = new Size(170, 27);
            authorTextBox.TabIndex = 2;
            // 
            // categoryTextBox
            // 
            categoryTextBox.Location = new Point(380, 20);
            categoryTextBox.Name = "categoryTextBox";
            categoryTextBox.PlaceholderText = "Category";
            categoryTextBox.Size = new Size(170, 27);
            categoryTextBox.TabIndex = 3;

            quantityTextBox.Location = new Point(570, 20);
            quantityTextBox.Name = "quantityTextBox";
            quantityTextBox.PlaceholderText = "Quantity";
            quantityTextBox.Size = new Size(100, 27);
            quantityTextBox.Text = "1";

            priceTextBox.Location = new Point(570, 55);
            priceTextBox.Name = "priceTextBox";
            priceTextBox.PlaceholderText = "Price";
            priceTextBox.Size = new Size(100, 27);
            priceTextBox.Text = "0.00";

            languageComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            languageComboBox.Location = new Point(680, 20);
            languageComboBox.Name = "languageComboBox";
            languageComboBox.Size = new Size(90, 28);
            languageComboBox.Items.AddRange(new object[] { "English", "ខ្មែរ" });
            languageComboBox.SelectedIndex = 0;
            languageComboBox.SelectedIndexChanged += languageComboBox_SelectedIndexChanged;

            coverPathTextBox.Location = new Point(20, 55);
            coverPathTextBox.Name = "coverPathTextBox";
            coverPathTextBox.PlaceholderText = "Book cover path (optional)";
            coverPathTextBox.Size = new Size(430, 27);

            browseCoverButton.Location = new Point(460, 53);
            browseCoverButton.Name = "browseCoverButton";
            browseCoverButton.Size = new Size(100, 31);
            browseCoverButton.Text = "Cover...";
            browseCoverButton.Click += browseCoverButton_Click;

            searchTextBox.Location = new Point(20, 140);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PlaceholderText = "Search title, author...";
            searchTextBox.Size = new Size(220, 27);
            searchTextBox.KeyDown += searchTextBox_KeyDown;

            filterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            filterComboBox.Location = new Point(250, 140);
            filterComboBox.Name = "filterComboBox";
            filterComboBox.Size = new Size(170, 28);
            filterComboBox.SelectedIndexChanged += filterComboBox_SelectedIndexChanged;
            // 
            // addButton
            // 
            addButton.Location = new Point(20, 92);
            addButton.Name = "addButton";
            addButton.Size = new Size(90, 36);
            addButton.TabIndex = 4;
            addButton.Text = " Add";
            addButton.IconChar = IconChar.Plus;
            addButton.IconColor = Color.White;
            addButton.IconFont = IconFont.Auto;
            addButton.Click += addButton_Click;
            // 
            // updateButton
            // 
            updateButton.Location = new Point(120, 92);
            updateButton.Name = "updateButton";
            updateButton.Size = new Size(100, 36);
            updateButton.TabIndex = 5;
            updateButton.Text = " Update";
            updateButton.IconChar = IconChar.Pen;
            updateButton.IconColor = Color.White;
            updateButton.IconFont = IconFont.Auto;
            updateButton.Click += updateButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Location = new Point(230, 92);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(95, 36);
            deleteButton.TabIndex = 6;
            deleteButton.Text = " Delete";
            deleteButton.IconChar = IconChar.Trash;
            deleteButton.IconColor = Color.White;
            deleteButton.IconFont = IconFont.Auto;
            deleteButton.Click += deleteButton_Click;
            // 
            // refreshButton
            // 
            refreshButton.Location = new Point(335, 92);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(95, 36);
            refreshButton.TabIndex = 7;
            refreshButton.Text = " Refresh";
            refreshButton.IconChar = IconChar.ArrowsRotate;
            refreshButton.IconColor = Color.White;
            refreshButton.IconFont = IconFont.Auto;
            refreshButton.Click += refreshButton_Click;

            clearButton.Location = new Point(440, 92);
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(95, 36);
            clearButton.TabIndex = 8;
            clearButton.Text = " Clear";
            clearButton.IconChar = IconChar.Broom;
            clearButton.IconColor = Color.White;
            clearButton.IconFont = IconFont.Auto;
            clearButton.Click += clearButton_Click;

            searchButton.Location = new Point(430, 137);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(90, 34);
            searchButton.Text = " Search";
            searchButton.IconChar = IconChar.MagnifyingGlass;
            searchButton.IconColor = Color.White;
            searchButton.IconFont = IconFont.Auto;
            searchButton.Click += searchButton_Click;

            exportButton.Location = new Point(530, 137);
            exportButton.Name = "exportButton";
            exportButton.Size = new Size(115, 34);
            exportButton.Text = " Export";
            exportButton.IconChar = IconChar.FileExcel;
            exportButton.IconColor = Color.White;
            exportButton.IconFont = IconFont.Auto;
            exportButton.Click += exportButton_Click;

            coverPictureBox.BorderStyle = BorderStyle.FixedSingle;
            coverPictureBox.Location = new Point(770, 105);
            coverPictureBox.Name = "coverPictureBox";
            coverPictureBox.Size = new Size(260, 350);
            coverPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            // 
            // statusLabel
            // 
            statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(20, 630);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(0, 20);
            statusLabel.TabIndex = 8;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1080, 700);
            Controls.Add(dataGridView);
            Controls.Add(titleTextBox);
            Controls.Add(authorTextBox);
            Controls.Add(categoryTextBox);
            Controls.Add(quantityTextBox);
            Controls.Add(priceTextBox);
            Controls.Add(languageComboBox);
            Controls.Add(coverPathTextBox);
            Controls.Add(browseCoverButton);
            Controls.Add(searchTextBox);
            Controls.Add(filterComboBox);
            Controls.Add(addButton);
            Controls.Add(updateButton);
            Controls.Add(deleteButton);
            Controls.Add(refreshButton);
            Controls.Add(clearButton);
            Controls.Add(searchButton);
            Controls.Add(exportButton);
            Controls.Add(coverPictureBox);
            Controls.Add(statusLabel);
            Name = "MainForm";
            Text = "Library Books";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }


        private DataGridView dataGridView = null!;
        private TextBox titleTextBox = null!;
        private TextBox authorTextBox = null!;
        private TextBox categoryTextBox = null!;
        private TextBox quantityTextBox = null!;
        private TextBox priceTextBox = null!;
        private ComboBox languageComboBox = null!;
        private TextBox coverPathTextBox = null!;
        private Button browseCoverButton = null!;
        private TextBox searchTextBox = null!;
        private ComboBox filterComboBox = null!;
        private IconButton addButton = null!;
        private IconButton updateButton = null!;
        private IconButton deleteButton = null!;
        private IconButton refreshButton = null!;
        private IconButton clearButton = null!;
        private IconButton searchButton = null!;
        private IconButton exportButton = null!;
        private PictureBox coverPictureBox = null!;
        private Label statusLabel = null!;
        private readonly ContextMenuStrip userContextMenu = new();
        private bool rightClickedSelectedRow;

        #endregion
    }
}
