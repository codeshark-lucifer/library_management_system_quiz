using System;
using System.Data;
//using MySql.Data.MySqlClient;
using MySqlConnector;

public class Database
{
    private readonly string connectionString;

    public Database(
        string server = "localhost",
        string database = "library_management_system_db",
        string user = "codeshark",
        string password = "root",
        string port = "3306"
    )
    {
        connectionString =
            $"Server={server};" +
            $"Port={port};" +
            $"Database={database};" +
            $"Uid={user};" +
            $"Pwd={password};" +
            "Connection Timeout=5;" +
            $"SslMode=Disabled;";
    }

    public bool Connect()
    {
        using MySqlConnection conn = new MySqlConnection(connectionString);
        conn.Open();
        return true;
    }

    public DataTable Query(
        string sql,
        params MySqlParameter[] parameters)
    {
        DataTable table = new DataTable();

        using MySqlConnection conn = new MySqlConnection(connectionString);
        using MySqlCommand command = new MySqlCommand(sql, conn);
        using MySqlDataAdapter adapter = new MySqlDataAdapter(command);

        if (parameters != null)
            command.Parameters.AddRange(parameters);

        conn.Open();

        adapter.Fill(table);

        return table;
    }

    public int Execute(
        string sql,
        params MySqlParameter[] parameters)
    {
        using MySqlConnection conn = new MySqlConnection(connectionString);
        using MySqlCommand command = new MySqlCommand(sql, conn);

        if (parameters != null)
            command.Parameters.AddRange(parameters);

        conn.Open();

        return command.ExecuteNonQuery();
    }

    public object Scalar(
        string sql,
        params MySqlParameter[] parameters)
    {
        using MySqlConnection conn = new MySqlConnection(connectionString);
        using MySqlCommand command = new MySqlCommand(sql, conn);

        if (parameters != null)
            command.Parameters.AddRange(parameters);

        conn.Open();

        return command.ExecuteScalar();
    }

    // CRUD operations for tb_books. Values are passed as parameters to avoid SQL injection.
    public DataTable GetBooks()
    {
        return Query("""
            SELECT book_id, title, author, category_id, quantity, price, cover_path, create_at, update_at
            FROM tb_books
            ORDER BY book_id DESC;
            """);
    }

    public DataTable SearchBooks(string searchText, string category = "")
    {
        return Query("""
            SELECT book_id, title, author, category_id, quantity, price, cover_path, create_at, update_at
            FROM tb_books
            WHERE (title LIKE @search OR author LIKE @search OR category_id LIKE @search)
              AND (@category = '' OR category_id = @category)
            ORDER BY book_id DESC;
            """,
            new MySqlParameter("@search", $"%{searchText}%"),
            new MySqlParameter("@category", category));
    }

    public DataTable GetCategories()
    {
        return Query("SELECT DISTINCT category_id FROM tb_books " +
            "WHERE category_id IS NOT NULL AND category_id <> '' ORDER BY category_id;");
    }

    public int GetInventoryCount()
    {
        return Convert.ToInt32(Scalar("SELECT COALESCE(SUM(quantity), 0) FROM tb_books;"));
    }

    public int AddBook(string title, string author, string category, int quantity, decimal price, string coverPath)
    {
        return Execute("""
            INSERT INTO tb_books (title, author, category_id, quantity, price, cover_path)
            VALUES (@title, @author, @category, @quantity, @price, @coverPath);
            """,
            new MySqlParameter("@title", title),
            new MySqlParameter("@author", author),
            new MySqlParameter("@category", category),
            new MySqlParameter("@quantity", quantity),
            new MySqlParameter("@price", price),
            new MySqlParameter("@coverPath", coverPath));
    }

    public int UpdateBook(int bookId, string title, string author, string category,
        int quantity, decimal price, string coverPath)
    {
        return Execute("""
            UPDATE tb_books
            SET title = @title, author = @author, category_id = @category,
                quantity = @quantity, price = @price, cover_path = @coverPath
            WHERE book_id = @bookId;
            """,
            new MySqlParameter("@bookId", bookId),
            new MySqlParameter("@title", title),
            new MySqlParameter("@author", author),
            new MySqlParameter("@category", category),
            new MySqlParameter("@quantity", quantity),
            new MySqlParameter("@price", price),
            new MySqlParameter("@coverPath", coverPath));
    }

    public int DeleteBook(int bookId)
    {
        return Execute("DELETE FROM tb_books WHERE book_id = @bookId;",
            new MySqlParameter("@bookId", bookId));
    }
}