namespace EE432.Desktop {
    internal static class Program {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args) {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            if ( args.Length == 0) {
                // need some help...
                Help();
            } else if (( args.Length == 2 ) && (System.String.Compare( args[0],"/TCPClient",true) == 0) && (System.String.Compare(args[1],"/GUI",true) == 0)) {
                Application.Run(new EE432.Net.TCP.TCPClientForm());
            } else if ((args.Length == 2) && (System.String.Compare(args[0], "/TCPServer", true) == 0) && (System.String.Compare(args[1], "/GUI", true) == 0)) {
                Application.Run(new EE432.Net.TCP.TCPServerForm());
            } else {
                Help();
            }
        }

        private static void Help() {
            System.Console.WriteLine("Examples:");
            System.Console.WriteLine("EE432.Desktop.exe         /TCPServer /GUI");
            System.Console.WriteLine("EE432.Desktop.exe         /TCPClient /GUI");
        }
    }
}