namespace QuanLyTourDuLich.GUI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
          
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string introPath = Path.Combine(Application.StartupPath, "Images", "intro.mp4");// Đường dẫn tới video intro
            if (File.Exists(introPath))
            {
                using (var intro = new frmIntroVideo(introPath))
                {
                    intro.ShowDialog();      // xem xong hoặc skip thì mới vào main
                }
            }
            Application.Run(new frmMain());
        }
    }
}