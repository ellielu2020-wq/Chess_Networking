using EEnnn.Diagnostics.Process;
using EEnnn.Math.NumericalMethods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EEnnn.Parallelization {
    public class ParallelizationManager {

        public static async Task<Boolean> ParallelizationDemo(String[] args ) {
            Boolean Results = true;            
            Double y = 0.0;

            Double x_min = 0.0;
            Double x_max = 0.0;
            Double x_delta = 0.0;
            Double x_current = 0.0;
            UInt16 n = 0;
            UInt16 m = 0;

            DateTime Start = DateTime.MinValue;
            DateTime End = DateTime.MinValue;

            if (args.Length <= 0) {
                help();
            } else if ((args.Length == 5) && (System.String.Compare(args[0], "/ParallelizationManager", true) == 0) &&
                (System.String.Compare(args[1], "/SingleProcess", true) == 0) &&
                (System.String.Compare(args[2], "/SineTaylorSeries", true) == 0)) {

                if (System.Double.TryParse(args[3], out x_current) == false) {
                    System.Console.WriteLine("Error: Invalid x_current!");
                } else if (System.UInt16.TryParse(args[4], out n) == false) {
                    System.Console.WriteLine("Error: Invalid n!");
                } else {
                    SineTaylorSeries Current = new SineTaylorSeries(x_current, n);
                    Current.CalculateSync();

                    System.Console.WriteLine(Current.Y); // TODO: Consider a different format.
                }

            } else if ((args.Length == 3) && (System.String.Compare(args[0], "/ParallelizationManager", true) == 0) &&
                (System.String.Compare(args[1], "/SingleThread", true) == 0) &&
                (System.String.Compare(args[2], "/SineTaylorSeries", true) == 0)) {

                SineTaylorSeries Sample = new SineTaylorSeries(System.Math.PI, 20);
                y = await Sample.CalulateAsync(System.Math.PI, 20);

                Start = DateTime.Now;
                for (double x = 0.0; x <= System.Math.PI; x += (System.Math.PI / 32)) {
                    // y = await Sample.CalulateAsync(x, 20);
                    y = Sample.CalculateSync(x, 20);
                }
                End = DateTime.Now;

                System.Console.WriteLine(Start);
                System.Console.WriteLine(End);
                System.Console.WriteLine(End - Start);
            } else if ((args.Length == 3) && (System.String.Compare(args[0], "/ParallelizationManager", true) == 0) &&
                (System.String.Compare(args[1], "/MultiThread", true) == 0) &&
                (System.String.Compare(args[2], "/SineTaylorSeries", true) == 0)) {

                SineTaylorSeries Sample;
                Thread SampleThread;
                System.Collections.Generic.Dictionary<SineTaylorSeries, Thread> Threads = new Dictionary<SineTaylorSeries, Thread>();
                // System.Collections.Concurrent.ConcurrentDictionary<SineTaylorSeries, Thread> Threads = new System.Collections.Concurrent.ConcurrentDictionary<SineTaylorSeries, Thread>();
                for (double x = 0.0; x <= System.Math.PI; x += (System.Math.PI / 32)) {
                    Sample = new SineTaylorSeries(x, 20);
                    SampleThread = new Thread(new ThreadStart(Sample.CalculateSync));
                    
                    Threads.TryAdd( Sample, SampleThread );
                }

                Start = DateTime.Now;
                foreach (Thread CurrentThread in Threads.Values) {
                    CurrentThread.Start();
                }

                bool AllDone = false;
                while ( AllDone == false ) {
                    AllDone = true;
                    foreach (Thread CurrentThread in Threads.Values) {
                        AllDone = AllDone & (CurrentThread.ThreadState == ThreadState.Stopped);
                    }
                }
                End = DateTime.Now;

                System.Console.WriteLine(Start);
                System.Console.WriteLine(End);
                System.Console.WriteLine(End - Start);

            } else if ((args.Length == 7) && (System.String.Compare(args[0], "/ParallelizationManager", true) == 0) &&
                (System.String.Compare(args[1], "/MultiProcess", true) == 0) &&
                (System.String.Compare(args[2], "/SineTaylorSeries", true) == 0)) {

                System.Collections.Concurrent.ConcurrentDictionary<EEnnn.Diagnostics.Process.ProcessManager, System.Threading.Thread> ProcessManagerThreads =
                    new System.Collections.Concurrent.ConcurrentDictionary<EEnnn.Diagnostics.Process.ProcessManager, System.Threading.Thread>();
                EEnnn.Diagnostics.Process.ProcessManager ChildProcessManager;
                System.Threading.ThreadStart ChildThreadStart;

                if (System.Double.TryParse(args[3], out x_min) == false) {
                    System.Console.WriteLine("Error: Invalid x_min!");
                } else if (System.Double.TryParse(args[4], out x_max) == false) {
                    System.Console.WriteLine("Error: Invalid x_max!");
                } else if ((System.UInt16.TryParse(args[5], out m) == false ) && ( m == 0 )) {
                    System.Console.WriteLine("Invalid m!");
                } else if ((System.UInt16.TryParse(args[6], out n) == false ) && ( n == 0 )) {
                    System.Console.WriteLine("Invalid n!");
                } else if ( x_max <= x_min ) {
                    System.Console.WriteLine("Error: Please provide x_min < x_max!");
                } else {                    
                    System.Console.WriteLine("???");
                    x_delta = (x_max - x_min) / (m - 1);
                    for (int m_index = 0; m_index < m; m_index++ ) {
                        x_current = x_min + (x_delta * m_index);

                        ChildProcessManager = new Diagnostics.Process.ProcessManager("EEnnn.Core.exe",
                            "/ParallelizationManager /SingleProcess /SineTaylorSeries " + x_current + " " + n);
                        ChildThreadStart = new ThreadStart(ChildProcessManager.UseProcessAsync);
                        ProcessManagerThreads.TryAdd(ChildProcessManager, new System.Threading.Thread(ChildThreadStart));
                    }
                    System.Console.WriteLine("!!!");

                    Start = DateTime.Now;

                    foreach (System.Threading.Thread CurrentThread in ProcessManagerThreads.Values) {
                        CurrentThread.Start();
                    }

                    System.Boolean Done = false;
                    while (Done == false) {
                        Done = true;
                        foreach (System.Threading.Thread CurrentThread in ProcessManagerThreads.Values) {
                            Done = Done & (CurrentThread.ThreadState == ThreadState.Stopped);
                        }
                    }

                    foreach (ProcessManager CurrentProcess in ProcessManagerThreads.Keys) {
                        System.Console.WriteLine(CurrentProcess.StandardOutput);
                    }

                    End  = DateTime.Now;

                    System.Console.WriteLine(Start);
                    System.Console.WriteLine(End);
                    System.Console.WriteLine(End - Start);
                }                
            }
            return( Results );
        }

        public static void help() {
            // Use a little reflection instead of hardcoding the name of the executable
            System.String ExecutableName = System.AppDomain.CurrentDomain.FriendlyName;

            System.Console.WriteLine("Usage (ParallelizationManager):");
            System.Console.WriteLine(ExecutableName + " /ParallelizationManager /SingleProcess /SineTaylorSeries 1.57 20");
            System.Console.WriteLine(ExecutableName + " /ParallelizationManager /SingleThread /SineTaylorSeries 0 3.14 20 32");
        }

    }
}
