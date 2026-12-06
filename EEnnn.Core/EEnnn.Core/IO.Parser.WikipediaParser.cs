using System;
using System.ComponentModel.Design;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Xml.Serialization;

namespace EEnnn.IO.Parser {

    public delegate void WikipediaParserEventRaised(object sender, WikipediaParserEventArgs e);

    public class WikipediaParserManager {

        public static void WikipediaParserDemo(string[] args) {

            System.Console.WriteLine("Count: " + args.Length);
            for (int i = 0; i < args.Length; i++) {
                System.Console.WriteLine("args[ " + i + " ] = " + args[i]);
            }

            if (args.Length < 2) {
                help();
            } else if ((args.Length == 3) &&
                (System.String.Compare(args[0], "/WikipediaParserManager", StringComparison.OrdinalIgnoreCase) == 0) &&
                (System.String.Compare(args[1], "/GetWriteAndExport", StringComparison.OrdinalIgnoreCase) == 0)) {

                // args[2] is the Url to parse
                // "https://en.wikipedia.org/wiki/Alabama"
                // EE433.HTMLParser.ProcessManager ProcessManager = new EE433.HTMLParser.ProcessManager("https://en.wikipedia.org/wiki/Alabama");
                // EE433.HTMLParser.WikipediaParser WikipediaParser = new EE433.HTMLParser.WikipediaParser(args[2]);
                EEnnn.IO.Parser.WikipediaParser WikipediaParser = new EEnnn.IO.Parser.WikipediaParser(args[2]);
                WikipediaParser.GetWriteAndExport();
                if (WikipediaParser.SystemStatus == SystemStatus.Successful) {
                    System.Console.WriteLine("Note: Successful!");
                    System.Console.WriteLine(WikipediaParser.ToString());
                } else {
                    System.Console.WriteLine("Note: Failure!");
                }
                System.Console.WriteLine(WikipediaParser.ToString());
            } else if ((args.Length == 2) &&
                (System.String.Compare(args[0], "/WikipediaParserManager", StringComparison.OrdinalIgnoreCase) == 0) &&
                (System.String.Compare(args[1], "/GetWriteAndExport", StringComparison.OrdinalIgnoreCase) == 0)) {

                String Url = "https://en.wikipedia.org/wiki/Alabama";
                EEnnn.IO.Parser.WikipediaParser WikipediaParser = new EEnnn.IO.Parser.WikipediaParser(Url);
                WikipediaParser.GetWriteAndExport();
                if (WikipediaParser.SystemStatus == SystemStatus.Successful) {
                    System.Console.WriteLine("Note: Successful!");
                    System.Console.WriteLine(WikipediaParser.ToString());
                } else {
                    System.Console.WriteLine("Note: Failure!");
                }
            } else if ((args.Length == 3) && 
                (String.Compare(args[0], "/WikipediaParserManager", true) == 0) && 
                (String.Compare(args[0], "/Test", true) == 0)) {

                String Url = args[1]; // "https://en.wikipedia.org/wiki/Alabama"
                WikipediaParser ExportParser = new WikipediaParser(Url);
                WikipediaParser ImportParser = null;
                FileInfo FileInfo = null;

                if (ExportParser.GetContentSync() == false) {
                    System.Console.WriteLine("Error: Failed to GetContentSync!");
                } else if (ExportParser.WriteContentSync(ref FileInfo) == false) {
                    System.Console.WriteLine("Error: Failed to WriteContentSync!");
                } else if (ExportParser.ExportAsXML(ref FileInfo) == false) {
                    System.Console.WriteLine("Error: Failed to ExportAsXML!");
                } else if (WikipediaParser.ImportAsXML(FileInfo, ref ImportParser) == false) {
                    System.Console.WriteLine("Error: Failed to ImportAsXML!");
                } else if (ExportParser.ExportAsJSON(ref FileInfo) == false) {
                    System.Console.WriteLine("Error: Failed to ExportAsJSON!");
                } else {
                    System.Console.WriteLine("Note: Successful!");
                    System.Console.WriteLine(ImportParser.ToString());
                }
            } else if ((args.Length == 4) &&
                (System.String.Compare(args[0], "/WikipediaParserManager", StringComparison.OrdinalIgnoreCase) == 0) &&
                (System.String.Compare(args[1], "/ConnectAndStreamFromTCPClient", StringComparison.OrdinalIgnoreCase) == 0)) {

                System.Net.IPAddress LocalIPAddress = System.Net.IPAddress.Parse(args[2]);
                int LocalPort = int.Parse(args[3]);

                EEnnn.IO.Parser.WikipediaParserTcpServer WikipediaParserTcpServer = new WikipediaParserTcpServer(LocalIPAddress, LocalPort);
                if (WikipediaParserTcpServer.ConnectAndStreamFromTCPClient() == false) {
                    System.Console.WriteLine("Error: Failed to ConnectAndStreamFromTCPClient!");
                } else {
                    System.Console.WriteLine("Note: Successful!");
                }
            } else if ((args.Length == 6) &&
                (System.String.Compare(args[0], "/WikipediaParserManager", StringComparison.OrdinalIgnoreCase) == 0) &&
                (System.String.Compare(args[1], "/ConnectAndStreamToServer", StringComparison.OrdinalIgnoreCase) == 0)) {

                String Url = "https://en.wikipedia.org/wiki/Alabama";
                System.Net.IPAddress RemoteIPAddress = System.Net.IPAddress.Parse(args[2]);
                int RemotePort = int.Parse(args[3]);
                System.Net.IPAddress LocalIPAddress = System.Net.IPAddress.Parse(args[4]);
                int LocalPort = int.Parse(args[5]);
                String Output = "";

                EEnnn.IO.Parser.WikipediaParser WikipediaParser = new EEnnn.IO.Parser.WikipediaParser(Url);
                EEnnn.IO.Parser.WikipediaParserTcpClient WikipediaParserTcpClient = new WikipediaParserTcpClient(LocalIPAddress, LocalPort);
                if (WikipediaParser.GetContentSync() == false) {
                    System.Console.WriteLine("Error: Failed to GetContentSync!");
                } else if (WikipediaParser.ExportAsXML( ref Output ) == false) {
                    System.Console.WriteLine("Error: Failed to ExportAsXml");
                } else if (WikipediaParserTcpClient.ConnectAndStreamToServer( RemoteIPAddress,RemotePort, Output) == false) {
                    System.Console.WriteLine("Error: Failed to ConnectAndStreamToServer!");
                } else {
                    System.Console.WriteLine("Note: Successful!");
                }
            } else {
                help();
            }
        }

        public static void help() {
            // Use a little reflection instead of hardcoding the name of the executable
            System.String ExecutableName = System.AppDomain.CurrentDomain.FriendlyName;

            System.Console.WriteLine("Usage (WikipediaParserManager):");
            System.Console.WriteLine(ExecutableName + " /WikipediaParserManager /Test");
            System.Console.WriteLine(ExecutableName + " /WikipediaParserManager /GetWriteAndExport");
            System.Console.WriteLine(ExecutableName + " /WikipediaParserManager /GetWriteAndExport \"https://en.wikipedia.org/wiki/Alabama\"");
            System.Console.WriteLine(ExecutableName + " /WikipediaParserManager /ConnectAndStreamFromTCPClient" ); // 
            System.Console.WriteLine(ExecutableName + " /WikipediaParserManager /ConnectAndStreamToServer"); // WikipediaParserTcpClient
        }

    }

    public class WikipediaParser : IGenericParser<WikipediaParser> {
        // https://docs.microsoft.com/en-us/dotnet/standard/serialization/
        // Note: utilzing an interface is unnecessary if developing a single instance.  The intention here 
        // is to have more "Parser" classes and all of them have consistent behavior

        public static event WikipediaParserEventRaised? ClassEvent;        
        private static System.String RootPath = @"en.wikipedia.org";

        public event WikipediaParserEventRaised? InstanceEvent;
        private System.String url;
        private DateTime startDate;
        private DateTime stopDate;
        private DateTime retrievalDate;
        private System.String title;
        private System.Collections.Generic.List<System.String> urlChildren;
        private System.Collections.Generic.List<System.String> urlArticles;
        private EEnnn.IO.Parser.ParseStatus parseStatus;
        private EEnnn.IO.Parser.SystemStatus systemStatus;
        private System.UInt64 chunkCount;
        private System.UInt64 charCount;
        private System.String contents;

        public string Url { get => url; set => url = value; }
        public DateTime StartDate { get => startDate; set => startDate = value; }
        public DateTime StopDate { get => stopDate; set => stopDate = value; }
        public DateTime RetrievalDate { get => retrievalDate; set => retrievalDate = value; }
        public string Title { get => title; set => title = value; }
        public List<string> UrlChildren { get => urlChildren; set => urlChildren = value; }
        public List<string> UrlArticles { get => urlArticles; set => urlArticles = value; }
        public ParseStatus ParseStatus { get => parseStatus; set => parseStatus = value; }
        public SystemStatus SystemStatus { get => systemStatus; set => systemStatus = value; }
        public ulong ChunkCount { get => chunkCount; set => chunkCount = value; }
        public ulong CharCount { get => charCount; set => charCount = value; }

        [XmlIgnore]
        public string Contents { get => contents; set => contents = value; }        

        static WikipediaParser() {
            // class level constructor.  Runs only once.
        }
        
        protected WikipediaParser() {
            this.url = "";
            this.startDate = DateTime.MinValue;
            this.stopDate = DateTime.MinValue;
            this.retrievalDate = DateTime.MinValue;
            this.title = "";
            this.urlChildren = new System.Collections.Generic.List<System.String>();
            this.urlArticles = new System.Collections.Generic.List<System.String>();
            this.parseStatus = EEnnn.IO.Parser.ParseStatus.Ready;
            this.systemStatus = SystemStatus.Unknown;
            this.chunkCount = 0;
            this.charCount = 0;
            this.contents = "";
        }

        public WikipediaParser(System.String Url) : this() {
            // TODO: need to validate the URL and throw an exception if invalid..
            this.url = Url;
        }

        public static bool ImportAsXML(string Contents, ref WikipediaParser? ImportedObject) {
            Boolean Results = false;
            System.Byte[] ByteArray;
            System.IO.MemoryStream MemoryStream;
            System.Xml.Serialization.XmlSerializer Serializer;

            if ((Contents.Length > 0)) {
                ByteArray = System.Text.Encoding.ASCII.GetBytes(Contents);
                MemoryStream = new System.IO.MemoryStream(ByteArray);
                Serializer = new System.Xml.Serialization.XmlSerializer(typeof(WikipediaParser));

                Serializer.UnknownNode += XmlSerializer_UnknownNode;
                Serializer.UnknownAttribute += XmlSerializer_UnknownAttribute;

                ImportedObject = (WikipediaParser) Serializer.Deserialize(MemoryStream);
                MemoryStream.Close();

                if (ImportedObject != null) {
                    ImportedObject.parseStatus = ParseStatus.Done;
                    ClassEvent?.Invoke(ImportedObject.GetType().ToString() + "(" + ImportedObject.Url + ")", 
                        new WikipediaParserEventArgs("Note: ImportAsXML", Results.ToString()));
                    Results = true;                
                } else {
                    // Note: Using reflection instead of hardcoding classname
                    ClassEvent?.Invoke(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name, 
                        new WikipediaParserEventArgs("Error: ImportAsXML", Results.ToString()));
                }                                
            } else {
                System.Console.WriteLine("Error: No valid FileName was found!");
            }
            return (Results);
        }

        public static bool ImportAsXML(FileInfo FileInfo, ref WikipediaParser? ImportedObject) {
            Boolean Results = false; ;
            System.String Contents;
            if (FileInfo.Exists == true) {
                Contents = System.IO.File.ReadAllText(FileInfo.FullName);
                Results = ImportAsXML(Contents, ref ImportedObject);
            } else {
                // already handled...
            }
            
            return (Results);
        }

        public static bool ImportAsJSON(string Contents, ref WikipediaParser? ImportedObject) {
            throw new NotImplementedException();
        }

        public static bool ImportAsJSON(FileInfo FileInfo, ref WikipediaParser? ImportedObject) {
            throw new NotImplementedException();
        }

        private static void XmlSerializer_UnknownNode(object? sender, System.Xml.Serialization.XmlNodeEventArgs? e) {
            // TODO: Handle the potential of null input arguments
            System.Console.WriteLine("Warning: Unknown Node.");
            System.Console.WriteLine(e.Name + '\t' + e.Text);
            ClassEvent?.Invoke(sender, new WikipediaParserEventArgs("Warning: Unknown Node.", e.Name + '\t' + e.Text));
        }

        private static void XmlSerializer_UnknownAttribute(object? sender, System.Xml.Serialization.XmlAttributeEventArgs? e) {
            // TODO: Handle the potential of null input arguments
            System.Xml.XmlAttribute attr = e.Attr;
            System.Console.WriteLine("Warning: Unknown attribute.");
            System.Console.WriteLine(attr.Name + "='" + attr.Value);
            ClassEvent?.Invoke(sender, new WikipediaParserEventArgs("Warning: Unknown attribute.", attr.Name + "='" + attr.Value));
        }

        public static System.String ParseTitle(System.String Contents) {
            // Note: Written as a static method so that I could leverage the regular expression/Filename in other projects
            System.Text.RegularExpressions.Regex TitleRegex;
            System.Text.RegularExpressions.MatchCollection TitleMatches;
            System.String Title;

            // TODO: Need some logic here...
            TitleRegex = new System.Text.RegularExpressions.Regex("<title>(.*?) - Wikipedia</title>|<title>(.*?)</title>", System.Text.RegularExpressions.RegexOptions.Multiline);
            TitleMatches = TitleRegex.Matches(Contents);
            if (TitleMatches.Count == 1) {
                Title = TitleMatches[0].Groups[1].ToString();
            } else {
                Title = "";
            }
            return (Title);
        }

        public static System.Collections.Generic.List<System.String> ParseUrlChildren(System.String Contents) {
            // Note: Written as a static method so that I could leverage the regular expression/Filename in other projects
            // TODO: Consider refining the regex or splitting into Data and meta links
            System.Text.RegularExpressions.Regex LinkRegex;
            System.Text.RegularExpressions.MatchCollection LinkMatches;
            System.String Link;
            System.Collections.Generic.List<System.String> Results = new();

            LinkRegex = new System.Text.RegularExpressions.Regex("<a href=\"(/wiki/.*?)\".*? title=\".*?\">(.*?)</a>", System.Text.RegularExpressions.RegexOptions.Multiline);
            LinkMatches = LinkRegex.Matches(Contents);

            foreach (System.Text.RegularExpressions.Match LinkMatch in LinkMatches) {
                Link = "https://en.wikipedia.org" + LinkMatch.Groups[1].ToString();
                Results.Add(Link);
            }
            return (Results);
        }

        public void GetWriteAndExport() {
            System.IO.FileInfo FileInfo = null;
            this.systemStatus = SystemStatus.Unknown;
            
            if (this.GetContentSync() == false) {
                this.systemStatus = SystemStatus.Failure;
            } else if (this.WriteContentSync(ref FileInfo) == false) {
                this.systemStatus = SystemStatus.Failure;
            } else if (this.ExportAsXML(ref FileInfo) == false) {
                this.systemStatus = SystemStatus.Failure;
            } else if (this.ExportAsJSON(ref FileInfo) == false) {
                this.systemStatus = SystemStatus.Failure;
            } else {
                this.systemStatus = SystemStatus.Successful;
            }   
        }

        public Boolean GetContentSync() {
            System.Boolean Results = false;
            // Note: make this configurable in the future...
            System.String UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/141.0.0.0 Safari/537.36";


            if (this.url.Contains("https://en.wikipedia.org/wiki") == true) {
                this.parseStatus = ParseStatus.InProgress;

                this.contents = ""; // this is where we make the synchronous call to the Wikipedia site...
                if (EEnnn.Net.Http.HttpManager.GetSync(this.url, UserAgent, out this.contents) == true) {
                    this.startDate = DateTime.Now;
                    this.retrievalDate = System.DateTime.Now;
                    this.chunkCount = (System.UInt64)this.contents.Split(" ").Length;
                    this.charCount = (System.UInt64)this.contents.Length;

                    // leverage the static/shared methods.
                    this.title = ParseTitle(this.contents);
                    this.urlChildren = ParseUrlChildren(this.contents);
                    foreach (String urlChild in this.urlChildren) {
                        if (urlChild.Contains("/Main_Page") == true) {
                            // Create special list?
                        } else if (urlChild.Contains("/Wikipedia:") == true) {
                            // Create special list?
                        } else if (urlChild.Contains("/Portal:") == true) {
                            // Create special list?
                        } else if (urlChild.Contains("/Special:") == true) {
                            // Create special list?
                        } else if (urlChild.Contains("/Talk:") == true) {
                            // Create special list?
                        } else if (urlChild.Contains("/File:") == true) {
                            // Create special list?
                        } else if (urlChild.Contains("/Help:") == true) {
                            // Create special list?
                        } else if (urlChild.Contains("/Category:") == true) {
                            // Create special list?
                        } else if (urlChild.Contains("/Template:") == true) {
                            // Create special list?
                        } else {
                            this.UrlArticles.Add(urlChild);
                        }
                    }
                    this.parseStatus = ParseStatus.Done;
                } else {
                    this.parseStatus = ParseStatus.Problem;
                }
                this.stopDate = DateTime.Now;
                Results = (this.contents.Length > 0);
            } else {
                this.contents = "";
                this.parseStatus = ParseStatus.Problem;
                Results = false;
            }
            InstanceEvent?.Invoke(this.GetType().ToString() + "(" + this.Url + ")", new WikipediaParserEventArgs("GetContentSync", Results.ToString()));
            // InstanceEvent?.Invoke(this, new WikipediaParserEventArgs("Note: GetContentSync", Results.ToString()));

            return (Results);
        }

        public Boolean WriteContentSync(ref System.IO.FileInfo? FileInfo) {
            System.Boolean Results = false;
            System.String Filename = "";

            if ((this.contents.Length > 0) && (this.title.Length > 0) && 
                ((Filename = EEnnn.Net.Http.HttpManager.GetFilename(this.title, "html")).Length > 0)) {
                this.parseStatus = ParseStatus.InProgress;

                try {
                    if (System.IO.Directory.Exists(RootPath + "\\HTML\\") == false) {
                        System.IO.Directory.CreateDirectory(RootPath + "\\HTML\\");
                    }
                    FileInfo = new FileInfo(RootPath + "\\HTML\\" + Filename);
                    System.IO.File.WriteAllText(FileInfo.FullName, this.contents);
                    this.parseStatus = ParseStatus.Done;
                    Results = true;
                } catch (Exception ex) {
                    FileInfo = null;
                    this.parseStatus = ParseStatus.Problem;
                    System.Console.WriteLine(ex.ToString());
                }
            } else {
                this.parseStatus = ParseStatus.Problem;
                FileInfo = null;
            }
            InstanceEvent?.Invoke(this.GetType().ToString() + "(" + this.Url + ")", new WikipediaParserEventArgs("WriteContentSync", Results.ToString()));
            return (Results);
        }

        public Boolean ExportAsXML(ref System.IO.FileInfo? FileInfo) {
            System.Boolean Results = false;
            System.String Filename = "";
            System.Xml.Serialization.XmlSerializer XmlSerializer;
            System.IO.StreamWriter StreamWriter;

            // Note: removed to (this.contents.Length > 0) to allow serialization without Contents (too big)
            if ((this.title.Length > 0) &&
                ((Filename = EEnnn.Net.Http.HttpManager.GetFilename(this.title, "xml")).Length > 0)) {
                this.parseStatus = ParseStatus.InProgress;

                try {
                    if (System.IO.Directory.Exists(RootPath + "\\XML\\") == false) {
                        System.IO.Directory.CreateDirectory(RootPath + "\\XML\\");
                    }
                    FileInfo = new FileInfo(RootPath + "\\XML\\" + Filename);
                    XmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(WikipediaParser));
                    StreamWriter = new System.IO.StreamWriter(FileInfo.FullName);

                    XmlSerializer.UnknownNode += XmlSerializer_UnknownNode;
                    XmlSerializer.UnknownAttribute += XmlSerializer_UnknownAttribute;

                    XmlSerializer.Serialize(StreamWriter, this);
                    StreamWriter.Close();

                    this.parseStatus = ParseStatus.Done;
                    Results = true;
                } catch (Exception ex) {
                    FileInfo = null;
                    this.parseStatus = ParseStatus.Problem;
                    System.Console.WriteLine(ex.ToString());
                }

            } else {
                this.parseStatus = ParseStatus.Problem;
                FileInfo = null;
            }
            InstanceEvent?.Invoke(this.GetType().ToString() + "(" + this.Url + ")", new WikipediaParserEventArgs("ExportAsXML", Results.ToString()));
            return (Results);
        }

        public Boolean ExportAsXML(ref System.String? output) {
            System.Boolean Results = false;
            System.Xml.Serialization.XmlSerializer XmlSerializer = new System.Xml.Serialization.XmlSerializer(this.GetType());
            System.IO.StringWriter StringWriter = new System.IO.StringWriter();

            if ((this.contents.Length > 0) && (this.title.Length > 0)) {
                this.parseStatus = ParseStatus.InProgress;

                try {
                    XmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(WikipediaParser));
                    

                    XmlSerializer.UnknownNode += XmlSerializer_UnknownNode;
                    XmlSerializer.UnknownAttribute += XmlSerializer_UnknownAttribute;

                    XmlSerializer.Serialize(StringWriter, this);
                    output = StringWriter.ToString();

                    StringWriter.Close();

                    this.parseStatus = ParseStatus.Done;
                    Results = true;
                } catch (Exception ex) {
                    output = "";
                    this.parseStatus = ParseStatus.Problem;
                    System.Console.WriteLine(ex.ToString());
                }

            } else {
                this.parseStatus = ParseStatus.Problem;
                output = "";
            }
            InstanceEvent?.Invoke(this.GetType().ToString() + "(" + this.Url + ")", new WikipediaParserEventArgs("ExportAsXML", Results.ToString()));
            return (Results);

        }


        public Boolean ExportAsJSON(ref System.IO.FileInfo? FileInfo) {
            System.Boolean Results = false;
            System.String Filename = "";
            System.String Output = "";

            if ((this.contents.Length > 0) && (this.title.Length > 0) && ((Filename = EEnnn.Net.Http.HttpManager.GetFilename(this.title, "json")).Length > 0)) {
                this.parseStatus = ParseStatus.InProgress;

                if (System.IO.Directory.Exists(RootPath + "\\JSON\\") == false) {
                    System.IO.Directory.CreateDirectory(RootPath + "\\JSON\\");
                }
                FileInfo = new FileInfo(RootPath + "\\JSON\\" + Filename);

                System.Text.Json.JsonSerializerOptions options = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };
                // Output = System.Text.Json.JsonSerializer.Serialize<EE433.HTMLParser.WikipediaParser>(this, options);
                // Output = System.Text.Json.JsonSerializer.Serialize<EE433.HTMLParser.WikipediaParser>(this);
                Output = System.Text.Json.JsonSerializer.Serialize<WikipediaParser>(this);
                // Output = System.Text.Json.JsonSerializer.Serialize(this);
                System.IO.File.WriteAllText(FileInfo.FullName, Output);

                this.parseStatus = ParseStatus.Done;
                Results = true;
            } else {
                this.parseStatus = ParseStatus.Problem;
                FileInfo = null;
            }

            InstanceEvent?.Invoke(this.GetType().ToString() + "(" + this.Url + ")", new WikipediaParserEventArgs("ExportAsJSON", Results.ToString()));
            return (Results);
        }

        public override string ToString() {
            System.Text.StringBuilder Results = new System.Text.StringBuilder();

            Results.Append("===============================================================================" + '\n');
            Results.Append("Url:                    " + this.Url + '\n');
            Results.Append("Title:                  " + this.Title + '\n');
            Results.Append("StartDate:              " + this.StartDate + '\n');
            Results.Append("StopDate:               " + this.StopDate + '\n');
            Results.Append("RetrievalDate:          " + this.RetrievalDate + '\n');
            Results.Append("UrlChildren (Count):    " + this.UrlChildren.Count + '\n');
            Results.Append("UrlArticles (Count):    " + this.UrlArticles.Count + '\n');
            Results.Append("ParseStatus:            " + this.ParseStatus.ToString() + '\n');
            Results.Append("ChunkCount:             " + this.ChunkCount + '\n');
            Results.Append("CharCount:              " + this.CharCount + '\n');
            Results.Append("===============================================================================" + '\n');
            // Return MyBase.ToString()
            return (Results.ToString());
        }
    }

    public sealed class WikipediaParserEventArgs : EventArgs {
        private String metadata;
        private String data;

        public string Metadata { get => metadata; }
        public String Data { get => data; }

        public WikipediaParserEventArgs(String metadata, String data) {
            this.metadata = metadata;
            this.data = data;
        }
    }

    // public delegate void WikipediaParserEventRaised(object sender, WikipediaParserEventArgs e);

    public class WikipediaParserTcpServer : System.Net.Sockets.TcpListener {

        public event WikipediaParserEventRaised WikipediaParserStreamReceived;

        public WikipediaParserTcpServer( IPAddress LocalIPAddress, int LocalPort ) : base(LocalIPAddress,LocalPort) {
            // nothing more yet...
        }

        public Boolean ConnectAndStreamFromTCPClient() {
            Boolean results = false;
            System.Net.Sockets.TcpClient TCPClient;
            System.Net.Sockets.NetworkStream NetworkStream;
            System.Byte[] buffer = new Byte[4194304];
            System.String data = "";
            System.Int32 datalength = 0;
            System.DateTime StartTime = System.DateTime.Now;
            WikipediaParser StreamedObject = null;
            System.IO.FileInfo FileInfo = null;

            System.Console.WriteLine("Starting server...");
            this.Start();

            TCPClient = this.AcceptTcpClient();
            NetworkStream = TCPClient.GetStream();

            while (( TCPClient.Connected == true) && (results == false) && ((DateTime.Now - StartTime).TotalSeconds < 60)) { 
                datalength = NetworkStream.Read(buffer, 0, buffer.Length);
                if ( datalength > 0 ) {                    
                    data = System.Text.Encoding.ASCII.GetString(buffer, 0, datalength);
                    System.IO.File.WriteAllText("data.txt", data);

                    results = WikipediaParser.ImportAsXML(data, ref StreamedObject);

                    if (StreamedObject != null) {
                        StreamedObject.ExportAsXML(ref FileInfo);
                        System.Console.WriteLine("StreamedObject writtem to " + FileInfo.Name);

                        buffer = System.Text.Encoding.ASCII.GetBytes("Thank you!");
                        NetworkStream.Write(buffer);
                    } else {
                        // Note: Should not get here... need to clean up logic
                    }
                } else {
                    // nothing to do yet...
                }
            }
            NetworkStream.Close();
            TCPClient.Close();

            System.Console.WriteLine("Stopping server...");
            this.Stop();
        
            return(results);
        }
    }

    public class WikipediaParserTcpClient : System.Net.Sockets.TcpClient {

        public event WikipediaParserEventRaised WikipediaParserStreamReceived;

        public WikipediaParserTcpClient( IPAddress LocalIPAddress, int LocalPort ) : base(new IPEndPoint(LocalIPAddress, LocalPort)) {
            // nothing more yet...
        }

        public Boolean ConnectAndStreamToServer(IPAddress RemoteIPAddress, int RemotePort, System.String data) {
            Boolean results = false;
            System.Net.Sockets.NetworkStream NetworkStream;
            System.Byte[] buffer = new Byte[4194304];
            System.Int32 datalength = 0;
            System.DateTime StartTime = System.DateTime.Now;

            // TODO: Need to validate including verifying RemoteIPAddress and FileInfo
            this.Connect(RemoteIPAddress, RemotePort);
            if (this.Connected) {
                NetworkStream = this.GetStream();
                // Warning: Making an assumption the file exists and is in the same folder...
                data = data.Replace("utf-16", "utf-8", StringComparison.OrdinalIgnoreCase ); // TODO: fix this hackary nonsense...
                buffer = System.Text.Encoding.ASCII.GetBytes(data);
                NetworkStream.Write(buffer);

                // Note: this is fragile and blocking...
                while ((this.Connected == true) && (results == false) && ((DateTime.Now - StartTime).TotalSeconds < 60)) {
                    datalength = NetworkStream.Read(buffer, 0, buffer.Length);
                    if (datalength > 0 ) {
                        data = System.Text.Encoding.ASCII.GetString(buffer, 0, datalength);
                        System.Console.WriteLine(data);
                    }
                }
                NetworkStream.Close();
                this.Close();
            } else {
                // Warning: Something went wrong...
            }

            return (results);
        }

        public Boolean ConnectAndStreamToServer(IPAddress RemoteIPAddress, int RemotePort, System.IO.FileInfo FileInfo) {
            Boolean results = false;
            System.String data;

            data = System.IO.File.ReadAllText( FileInfo.Name );
            results = ConnectAndStreamToServer(RemoteIPAddress, RemotePort, data);

            return (results);
        }

    }
}