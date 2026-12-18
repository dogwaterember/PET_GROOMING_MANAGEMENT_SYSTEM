using PGMS_Logic;
namespace PGMS_Form
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Creates the default admin account if none yet exist
            var setup = new UserLogic().EnsureDefaultAdmin();
            if (!setup.Success)
            {
                MessageBox.Show(setup.Message, "Startup error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

             Application.Run(new Login());
        }
    }
}