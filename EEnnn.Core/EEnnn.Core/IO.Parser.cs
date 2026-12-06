namespace EEnnn.IO.Parser {

    // Note: These parseStatus probably seem strange and could be decoupled into two enums
    // Written like this to facillitate a mutli-threaded/tasked approach
    public enum ParseStatus {
        Unknown,
        Problem,
        Ready,
        InProgress,
        Done
    }

    public enum SystemStatus {
        Unknown,
        Successful,
        Failure
    }

    public interface IGenericParser<T> {
        public abstract static Boolean ImportAsXML(String Contents, ref T? ImportedObject);
        public abstract static Boolean ImportAsXML(System.IO.FileInfo FileInfo, ref T? ImportedObject);
        public abstract static Boolean ImportAsJSON(String Contents, ref T? ImportedObject);
        public abstract static Boolean ImportAsJSON(System.IO.FileInfo FileInfo, ref T? ImportedObject);
        public ParseStatus ParseStatus { get; }
        public Boolean GetContentSync();
        public Boolean WriteContentSync(ref System.IO.FileInfo? FileInfo);
        public Boolean ExportAsXML(ref System.IO.FileInfo? FileInfo);

        // Add JSON support
        public Boolean ExportAsJSON(ref System.IO.FileInfo? FileInfo);

    }

}