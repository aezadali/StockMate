namespace SIMS;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        try
        {
            ApplicationConfiguration.Initialize();
            Data.DatabaseHelper.InitializeDatabase();
            Application.Run(new SIMS.Forms.LoginForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Application Error: {ex.Message}\n{ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }    
}