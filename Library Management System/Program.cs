namespace Library_Management_System
{
    internal static class Program
    {

        public static Database database { get; private set; } = new Database();
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                database = new Database(
                     "127.0.0.1",
                     "library_management_system_db",    // database
                     "root",    // user
                     "NewRootPassword123",         // password
                     "3306"          // port 
                 );

                // Test the connection before opening the form. Any MySQL error
                // (including invalid credentials) is displayed below.
                database.Connect();

            } catch (Exception ex)
            {
                MessageBox.Show($"Failed to connect to the database: {ex.Message}", "Database Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Exit the application if the database connection fails
            }
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}