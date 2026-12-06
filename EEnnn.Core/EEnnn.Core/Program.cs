using EEnnn.IO.Serial;
using EEnnn.IO.Parser;
using System.Security.Principal;

namespace EEnnn.IO;

internal class Program {
    // static void Main(string[] args) {
    static async Task Main(string[] args) {
        int index;

        System.Console.WriteLine("Count: " + args.Length);
        for (index = 0; index < args.Length; index++) {
            System.Console.WriteLine("args[ " + index + " ] = " + args[index]);
        }

        if ((args.Length >= 1) && (String.Compare(args[0], "/SerializationManager", true) == 0)) {
            EEnnn.IO.Serialization.SerializationManager.SerializationDemo(args); // passes the entire command line args array to the helper function 
        } else if ((args.Length >= 1) && (String.Compare(args[0], "/ParallelizationManager", true) == 0)) {
            EEnnn.Parallelization.ParallelizationManager.ParallelizationDemo(args);
        } else if ((args.Length >= 1) && (String.Compare(args[0], "/WikipediaParserManager", true) == 0)) {
            EEnnn.IO.Parser.WikipediaParserManager.WikipediaParserDemo(args);
        } else if ((args.Length >= 1) && (String.Compare(args[0], "/SerialPortManager", true) == 0)) {
            EEnnn.IO.Serial.SerialPortManager.SerialPortDemo(args);
        } else if ((args.Length >= 2) && (String.Compare(args[0], "/MediaManager", true) == 0)) {
            EEnnn.IO.Media.MediaManager.MediaManagerDemo(args);
        } else if ((args.Length == 1) && (String.Compare(args[0], "/Beta", true) == 0)) {
            // EEnnn.IO.Media.MediaManager.OpenAndSaveBMP();
            // EEnnn.IO.Media.MediaManager.OpenAndSaveMP3();
            // EEnnn.Diagnostics.Process.ProcessManager.UseProcessInteractively("cmd.exe", "/c ping 192.168.1.254");
            // EEnnn.Diagnostics.Process.ProcessManager.UseProcessInteractively("notepad.exe", "something.txt");

            System.Data.DataTable SourceTable = new System.Data.DataTable("SourceTable");
            System.Data.DataTable QuizTable = null;

            // SourceTable.Columns.Add("Name",typeof(System.String));
            // SourceTable.Columns.Add("Description",typeof(System.String));

            // SourceTable.ReadXmlSchema("SourceTable.xsd");
            // SourceTable.ReadXml("SourceTable.xml");

            // RespondusParser.GenerateMultipleChoiceQuiz(SourceTable, "", "", 6, ref QuizTable);
            String Contents;
            System.Data.DataTable ResultsTable = null;

            Contents = System.IO.File.ReadAllText("List of U.S. states Truncated.csv");

            Data.DataTable.ParseCSV(Contents, false, ref ResultsTable);

        } else if ((args.Length == 2) && (String.Compare(args[0], "/W3SchoolsParser", true) == 0) && (String.Compare(args[1], "/ParseHTMLElementReference", true) == 0)) {
            System.Data.DataTable HTMLElementReferenceTable = null;

            if (W3SchoolsParser.ParseHTMLElementReference(ref HTMLElementReferenceTable) == false) {
                System.Console.WriteLine("Error: Failed to ParseHTMLElementReference!");
            } else {
                System.Console.WriteLine("Note: Successful!");
            }
        } else if ((args.Length == 2) && (String.Compare(args[0], "/W3SchoolsParser", true) == 0) && (String.Compare(args[1], "/GenerateHTMLElementReferenceQuiz", true) == 0)) {
            System.Data.DataTable HTMLElementReferenceTable = null;
            System.Data.DataTable HTMLElementReferenceQuizTable = null;

            if (System.IO.File.Exists("HTMLElementReferenceTable.xsd") == false) {
                System.Console.WriteLine("Error: No 'HTMLElementReferenceTable.xsd' file exists for import!");
            } else if (System.IO.File.Exists("HTMLElementReferenceTable.xml") == false) {
                System.Console.WriteLine("Error: No 'HTMLElementReferenceTable.xml' file exists for import!");
            } else {
                HTMLElementReferenceTable = new System.Data.DataTable();
                HTMLElementReferenceTable.ReadXmlSchema("HTMLElementReferenceTable.xsd");
                HTMLElementReferenceTable.ReadXml("HTMLElementReferenceTable.xml");

                if (W3SchoolsParser.GenerateHTMLElementReferenceQuiz(HTMLElementReferenceTable, 6, ref HTMLElementReferenceQuizTable) == false) {
                    System.Console.WriteLine("Error: Failed to GenerateHTMLElementReferenceQuiz!");
                } else {
                    System.Console.WriteLine("Note: Successful!");
                }
            }
        } else if ((args.Length == 2) && (String.Compare(args[0], "/W3SchoolsParser", true) == 0) && (String.Compare(args[1], "/ParseCSSPropertiesReference", true) == 0)) {
            System.Data.DataTable CSSPropertiesReferenceTable = null;

            if (W3SchoolsParser.ParseCSSPropertiesReference(ref CSSPropertiesReferenceTable) == false) {
                System.Console.WriteLine("Error: Failed to ParseCSSPropertiesReference!");
            } else {
                System.Console.WriteLine("Note: Successful!");
            }
        } else if ((args.Length == 2) && (String.Compare(args[0], "/W3SchoolsParser", true) == 0) && (String.Compare(args[1], "/GenerateCSSPropertiesReferenceQuiz", true) == 0)) {
            System.Data.DataTable CSSPropertiesReferenceTable = null;
            System.Data.DataTable CSSPropertiesReferenceQuizTable = null;

            if (System.IO.File.Exists("CSSPropertiesReferenceTable.xsd") == false) {
                System.Console.WriteLine("Error: No 'CSSPropertiesReferenceTable.xsd' file exists for import!");
            } else if (System.IO.File.Exists("CSSPropertiesReferenceTable.xml") == false) {
                System.Console.WriteLine("Error: No 'CSSPropertiesReferenceTable.xml' file exists for import!");
            } else {
                CSSPropertiesReferenceTable = new System.Data.DataTable();
                CSSPropertiesReferenceTable.ReadXmlSchema("CSSPropertiesReferenceTable.xsd");
                CSSPropertiesReferenceTable.ReadXml("CSSPropertiesReferenceTable.xml");

                if (W3SchoolsParser.GenerateCSSPropertiesReferenceQuiz(CSSPropertiesReferenceTable, 6, ref CSSPropertiesReferenceQuizTable) == false) {
                    System.Console.WriteLine("Error: Failed to GenerateCSSPropertiesReferenceQuiz!");
                } else {
                    System.Console.WriteLine("Note: Successful!");
                }
            }
        } else if ((args.Length == 2) && (String.Compare(args[0], "/W3SchoolsParser", true) == 0) && (String.Compare(args[1], "/ParsePHPArrayFunctions", true) == 0)) {
            System.Data.DataTable ParsePHPArrayFunctionsTable = null;

            if (W3SchoolsParser.ParsePHPArrayFunctions(ref ParsePHPArrayFunctionsTable) == false) {
                System.Console.WriteLine("Error: Failed to ParsePHPArrayFunctions!");
            } else {
                System.Console.WriteLine("Note: Successful!");
            }
        } else if ((args.Length == 2) && (String.Compare(args[0], "/W3SchoolsParser", true) == 0) && (String.Compare(args[1], "/GeneratePHPArrayFunctionsQuiz", true) == 0)) {
            System.Data.DataTable PHPArrayFunctionsTable = null;
            System.Data.DataTable PHPArrayFunctionsQuizTable = null;

            if (System.IO.File.Exists("PHPArrayFunctionsTable.xsd") == false) {
                System.Console.WriteLine("Error: No 'PHPArrayFunctionsTable.xsd' file exists for import!");
            } else if (System.IO.File.Exists("PHPArrayFunctionsTable.xml") == false) {
                System.Console.WriteLine("Error: No 'PHPArrayFunctionsTable.xml' file exists for import!");
            } else {
                PHPArrayFunctionsTable = new System.Data.DataTable();
                PHPArrayFunctionsTable.ReadXmlSchema("PHPArrayFunctionsTable.xsd");
                PHPArrayFunctionsTable.ReadXml("PHPArrayFunctionsTable.xml");

                // System.Console.WriteLine(PHPArrayFunctionsTable.Rows.Count);
                // System.Console.WriteLine(PHPArrayFunctionsTable.Columns.Count);

                if (W3SchoolsParser.GeneratePHPArrayFunctionsQuiz(PHPArrayFunctionsTable, 6, ref PHPArrayFunctionsQuizTable) == false) {
                    System.Console.WriteLine("Error: Failed to GeneratePHPArrayFunctionsQuiz!");
                } else {
                    System.Console.WriteLine("Note: Successful!");
                }
            }
        } else {
            Help();
        }

    }

    private static void Help() {
        // System.Console.WriteLine("Examples:");
        // System.Console.WriteLine("EEnnn.CoreDemo.exe         /TCPServer <IPAddress> <Port>");

        EEnnn.IO.Serialization.SerializationManager.help();
        System.Console.WriteLine();
        EEnnn.Parallelization.ParallelizationManager.help();
        System.Console.WriteLine();
        EEnnn.IO.Parser.WikipediaParserManager.help();
        System.Console.WriteLine();
        EEnnn.IO.Serial.SerialPortManager.help();
        System.Console.WriteLine();
    }
}


// Snips...
        //} else if ((args.Length == 2) && (String.Compare(args[0], "/SerialPortManager", true) == 0) && (String.Compare(args[1], "/GetPortNames", true) == 0)) {
        //    String[] Results = EEnnn.IO.Serial.SerialPortManager.GetPortNames();

        //    foreach (String Result in Results) {
        //        System.Console.WriteLine(Result);
        //    }
        //} else if ((args.Length == 2) && (String.Compare(args[0], "/SerialPortManager", true) == 0) && (String.Compare(args[1], "/Connect", true) == 0)) {
        //    // String PortName = args[2];
        //    SerialPortManager SerialPortManager = new SerialPortManager("COM10", 9600, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
        //    System.Threading.CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        //    System.Threading.CancellationToken cancellationToken;
        //    System.String feedback;
        //    System.Boolean done = false;

        //    cancellationToken = cancellationTokenSource.Token;

        //    SerialPortManager.BeginConnect(cancellationToken);
        //    // SerialPortManager.ReadLineAsync(cancellationTokenSource.Token);
        //    do {
        //        System.Console.WriteLine("Type 'exit' to quit!");
        //        feedback = System.Console.ReadLine();
        //        if (System.String.Compare(feedback, "exit", true) != 0) {
        //            // await TCPClient.WriteAsync(feedback, cancellationToken);
        //            await SerialPortManager.WriteLineAsync(feedback, cancellationToken);
        //        } else {
        //            done = true;
        //        }
        //    } while (done == false);
        //    cancellationTokenSource.Cancel(false);
            //} else if ((args.Length == 2) && (String.Compare(args[0], "/WikipediaParser", true) == 0)) {
            //    String Url = args[1]; // "https://en.wikipedia.org/wiki/Alabama"
            //    WikipediaParser ExportParser = new WikipediaParser(Url);
            //    WikipediaParser ImportParser = null;
            //    FileInfo FileInfo = null;

            //    if (ExportParser.GetContentSync() == false) {
            //        System.Console.WriteLine("Error: Failed to GetContentSync!");
            //    } else if (ExportParser.WriteContentSync(ref FileInfo) == false) {
            //        System.Console.WriteLine("Error: Failed to WriteContentSync!");
            //    } else if (ExportParser.ExportAsXML(ref FileInfo) == false) {
            //        System.Console.WriteLine("Error: Failed to ExportAsXML!");
            //    } else if (WikipediaParser.ImportAsXML(FileInfo, ref ImportParser) == false) {
            //        System.Console.WriteLine("Error: Failed to ImportAsXML!");
            //    } else if (ExportParser.ExportAsJSON(ref FileInfo) == false) {
            //        System.Console.WriteLine("Error: Failed to ExportAsJSON!");
            //    } else {
            //        System.Console.WriteLine("Note: Successful!");
            //        System.Console.WriteLine(ImportParser.ToString());
            //    }
            //} else if ((args.Length == 3) && (String.Compare(args[0], "/WikipediaParser", true) == 0) && (String.Compare(args[1], "/GetWriteAndExport", true) == 0)) {
            //    String Url = args[2]; // "https://en.wikipedia.org/wiki/Alabama"
            //    WikipediaParser ExportParser = new WikipediaParser(Url);
            //    FileInfo FileInfo = null;

            //    ExportParser.GetWriteAndExport();
            //    if (ExportParser.SystemStatus == SystemStatus.Successful) {
            //        System.Console.WriteLine("Note: Successful!");
            //        System.Console.WriteLine(ExportParser.ToString());
            //    } else {
            //        System.Console.WriteLine("Note: Failure!");
            //    }
