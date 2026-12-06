using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EEnnn.Math.NumericalMethods {
    //public class NumericalMethodsManager {            

    //}

    public class SineTaylorSeries {
        private double x = 0.0;
        private double y = 0.0;
        private uint n = 1;
        private DateTime startTime;
        private DateTime endTime;

        public double X { get => x; set => x = value; }
        public double Y {  get => y; set => y = value; }
        public uint N { get => n; set => n = value; }
        public DateTime StartTime { get => startTime; }
        public DateTime EndTime { get => endTime; }

        public SineTaylorSeries(double x, uint n) {
            // TODO: Consider some validation?
            this.x = x; 
            this.n = n;
            this.startTime = DateTime.MinValue;
            this.endTime = DateTime.MinValue;
        }

        private double Calculate() {
            if (n == 0) {
                System.Console.WriteLine("Error: Invalid n!");
                this.y = 0.0;
            } else {
                Double results = 0;

                this.startTime = DateTime.Now;

                for (uint n_index = 1; n_index < n; n_index++) {
                    results += (Double) (System.Math.Pow(-1, n_index + 1) * System.Math.Pow(x, (2 * n_index - 1)) / Factorial((2 * n_index - 1)));
                    // System.Console.WriteLine(n_index + "," + Factorial((2 * n_index - 1)) + ": " + results);
                }
                // System.Threading.Thread.Sleep( new System.Random().Next(500, 1500 ));
                System.Threading.Thread.Sleep(500);
                this.endTime = DateTime.Now;

                this.y = results;
            }
            return (this.y);
        }



        public void CalculateSync() {
            this.Calculate();
        }

        public Double CalculateSync( double x, uint n ) {
            this.x = x;
            this.n = n;

            this.CalculateSync();

            return( this.y );
        }

        public async Task<Double> CalulateAsync( double x, uint n) {
            Double results = 0.0;
            
            this.X = x;
            this.N = n;

            this.CalculateSync();

            results = this.y;

            return (results);
        }


        private Double Factorial(Double n) {
            Double results = 1;

            while (n > 1) {
                results = results * n;
                n--;
            }

            return (results);
        }
    }

}
