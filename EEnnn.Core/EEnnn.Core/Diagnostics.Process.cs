using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EEnnn.Diagnostics.Process {

    public delegate void ProcessStartedEventHandler(object sender, ProcessEventArgs e);
    public delegate void ProcessDisposedEventHandler(object sender, ProcessEventArgs e);
    public delegate void ProcessExitedEventHandler(object sender, ProcessEventArgs e);
    public delegate void ProcessReceivedErrorEventHandler(object sender, ProcessEventArgs e);
    public delegate void ProcessReceivedOutputEventHandler(object sender, ProcessEventArgs e);

    // TODO: Revise function naming, nulls, and threadsafe.
    public class ProcessManager {

        public event ProcessStartedEventHandler? ProcessStarted;
        public event ProcessDisposedEventHandler? ProcessDisposed;
        public event ProcessExitedEventHandler? ProcessExited;
        public event ProcessReceivedErrorEventHandler? ProcessReceivedError;
        public event ProcessReceivedOutputEventHandler? ProcessReceivedOutput;

        protected System.Diagnostics.Process process;
        protected ProcessStartInfo processStartInfo;
        protected System.IO.StreamWriter streamWriterInput;
        protected System.IO.StreamReader streamReaderOutput;
        protected System.IO.StreamReader streamReaderError;
        protected System.String standardInput = "";
        protected System.Text.StringBuilder standardOutput = new System.Text.StringBuilder();
        protected System.Text.StringBuilder standardError = new System.Text.StringBuilder();

        private System.String filename = "";
        private System.String arguments = "";
        private System.UInt16 waitForExitInteger = 0;

        public string Filename { get => filename; }
        public string Arguments { get => arguments; }
        public ushort WaitForExitInteger { get => waitForExitInteger; }
        public String StandardOutput { get => this.standardOutput.ToString(); }

        public String StandardError {  get => this.standardError.ToString(); }

        public int ExitCode() {
            int results = -1;

            if ((this.process != null) && (this.process.HasExited == true)) {
                results = this.process.ExitCode;
            } else {
                // nothing yet...
            }
            return (results);
        }
        public ProcessManager(System.String Filename, System.String Arguments) {
            // need some validation...
            if ((Filename == "") || (System.IO.File.Exists(Filename) == false)) {
                throw new System.Exception("Error: No Filename was provided!");
            } else {
                this.filename = Filename;
                this.arguments = Arguments;
            }
        }

        public void Clear() {
            if ((this.process == null) || ((this.process != null) && (this.process.HasExited == true))) {
                this.filename = "";
                this.arguments = "";
                this.waitForExitInteger = 0;

                this.standardInput = "";
                this.standardOutput.Clear();
                this.standardError.Clear();
            } else {
                // nothing yet
            }
        }

        public System.Int32 UseProcessInteractively() {
            System.Int32 ret = 1;

            try {
                this.processStartInfo = new ProcessStartInfo();
                if ((this.Filename == "")) {
                    throw new System.Exception("Error: No Filename was provided!");
                } else {
                    this.processStartInfo.FileName = this.Filename;
                    this.processStartInfo.Arguments = this.Arguments;
                    System.Console.WriteLine(this.processStartInfo.FileName + " " + this.processStartInfo.Arguments);

                    this.processStartInfo.CreateNoWindow = false;
                    this.processStartInfo.RedirectStandardOutput = false;
                    this.processStartInfo.RedirectStandardInput = false;
                    this.processStartInfo.RedirectStandardError = false;
                    this.processStartInfo.UseShellExecute = true;
                    this.processStartInfo.WindowStyle = ProcessWindowStyle.Normal;

                    this.process = System.Diagnostics.Process.Start(this.processStartInfo);
                    // Me.process.WaitForExit(Me.WaitForExitInteger)
                    //foreach (System.String StandardInputByLine in this.standardInput.Split('\n')) {
                    //    this.process.StandardInput.WriteLine(StandardInputByLine);
                    //}

                    this.process.WaitForExit();

                    ret = this.process.ExitCode;
                    System.Console.WriteLine(process.StandardOutput.ToString());
                }                    
            } catch (Exception ex) {
                System.Console.WriteLine(ex.ToString());
            }
            return (ret);
        }

        public static System.Int32 UseProcessInteractively(System.String Filename, System.String Arguments) {
            EEnnn.Diagnostics.Process.ProcessManager processManager = new ProcessManager(Filename, Arguments);

            return (processManager.UseProcessInteractively());
        }

        public void UseProcessAsync() {
            this.UseProcess();
        }

        public System.Int32 UseProcess() {
            System.Int32 ret = 0;
            System.Threading.Thread ThreadOutput;
            System.Threading.Thread ThreadError;

            try {
                this.standardError.Length = 0;
                this.standardOutput.Length = 0;

                this.processStartInfo = new ProcessStartInfo();
                if ((this.Filename == "")) {
                    throw new System.Exception("Error: No Filename was provided!");
                } else {
                    this.processStartInfo.FileName = this.Filename;
                    this.processStartInfo.Arguments = this.Arguments;
                    System.Console.WriteLine(this.processStartInfo.FileName + " " + this.processStartInfo.Arguments);

                    this.processStartInfo.CreateNoWindow = true;
                    this.processStartInfo.RedirectStandardOutput = true;
                    this.processStartInfo.RedirectStandardInput = true;
                    this.processStartInfo.RedirectStandardError = true;
                    this.processStartInfo.UseShellExecute = false;
                    this.processStartInfo.WindowStyle = ProcessWindowStyle.Normal;

                    // Me.process = System.Diagnostics.Process.Start(Me.processStartInfo)
                    this.process = new System.Diagnostics.Process();
                    this.process.StartInfo = this.processStartInfo;
                    this.process.EnableRaisingEvents = true;
                    this.process.Start();

                    this.streamReaderOutput = this.process.StandardOutput;
                    this.streamReaderError = this.process.StandardError;
                    this.streamWriterInput = this.process.StandardInput;

                    // ProcessStarted?.Invoke(null/* TODO Change to default(_) if this is not a reference type */, null/* TODO Change to default(_) if this is not a reference type */);
                    // ProcessStarted?.Invoke(this)
                    ProcessStarted?.Invoke(this.process.Id, new ProcessEventArgs("ProcessStarted", this.ToString()));

                    ThreadOutput = new System.Threading.Thread(new System.Threading.ThreadStart(this.ReadOutput));
                    ThreadError = new System.Threading.Thread(new System.Threading.ThreadStart(this.ReadError));

                    ThreadOutput.Start();
                    ThreadError.Start();

                    // Me.process.BeginOutputReadLine()
                    // Me.process.BeginErrorReadLine()

                    //foreach (string StandardInputByLine in this.standardInput.Split('\n')) {
                    //    this.streamWriterInput.WriteLine(StandardInputByLine);
                    //    System.Console.WriteLine(StandardInputByLine);
                    //}

                    this.process.WaitForExit();

                    // ThreadOutput.Abort();
                    // ThreadError.Abort();

                    ret = this.process.ExitCode;
                }
                    
            } catch (Exception ex) {
                System.Console.WriteLine(ex.ToString());
            }
            return (ret);
        }

        public void ReadError() {
            string strTemp;

            do {
                strTemp = this.streamReaderError.ReadLine();
                // System.Console.WriteLine("Error: " & Me._StreamReaderError.ReadLine())
                if ((strTemp != "")) {
                    this.standardError.Append(strTemp + '\n');
                    ProcessReceivedError?.Invoke(this.process.Id,new ProcessEventArgs("ProcessReceivedError",strTemp));
                }
            }
            while (true);
        }

        public void ReadOutput() {
            string strTemp;

            do {
                strTemp = this.streamReaderOutput.ReadLine();
                // System.Console.WriteLine("Output: " & Me._StreamReaderOutput.ReadLine())
                if ((strTemp != "")) {
                    this.standardOutput.Append(strTemp + '\n');
                    ProcessReceivedOutput?.Invoke(this.process.Id,new ProcessEventArgs("ProcessReceivedOutput", strTemp)); 
                }
            }
            while (true);
        }

        public void Dispose() {
            this.process.Close();
            this.process.Dispose();
        }

        protected void Disposed(System.Object sender, System.EventArgs e) {
            ProcessDisposed?.Invoke(sender, new ProcessEventArgs("ProcessDisposed",e.ToString()));
        }

        protected void Exited(System.Object sender, System.EventArgs e) {
            ProcessExited?.Invoke(sender, new ProcessEventArgs("ProcessDisposed", e.ToString()));
        }

        public override System.String ToString() {
            System.Text.StringBuilder Results = new System.Text.StringBuilder();

            Results.Append("===============================================================================" + '\n');
            Results.Append("Filename:                                 " + this.filename + '\n');
            Results.Append("Arguments:                                " + this.arguments + '\n');
            Results.Append("StandardInput.Length:                     " + this.standardInput.Length + '\n');
            Results.Append("StandardOutput.Length:                    " + this.standardOutput.Length + '\n');
            Results.Append("StandardError.Length:                     " + this.standardError.Length + '\n');
            Results.Append("ExitCode:                                 " + this.ExitCode + '\n');
            Results.Append("===============================================================================" + '\n');

            return (Results.ToString());
        }
    }

    public class ProcessEventArgs : System.EventArgs {

        public System.String Metadata;
        public System.String Data;
        public System.DateTime DateTime;

        public ProcessEventArgs(String metadata, System.String data) {
            this.Metadata = metadata;
            this.Data = data;
            this.DateTime = System.DateTime.Now;
        }
    }
}

