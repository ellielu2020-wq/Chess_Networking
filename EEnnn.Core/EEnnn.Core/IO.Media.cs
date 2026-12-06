using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EEnnn.IO.Media {
    public class Image {
    }
    public class Video { 
    
    }

    public class MediaManager {

        public static void MediaManagerDemo(string[] args) {


            System.Console.WriteLine("Count: " + args.Length);
            for (int i = 0; i < args.Length; i++) {
                System.Console.WriteLine("args[ " + i + "] = " + args[i]);
            }

            if ((args.Length == 2) && (String.Compare(args[0], "/MediaManager", true) == 0) && (String.Compare(args[1], "/OpenStreamAndPlayMP3", true) == 0)) {
                OpenStreamAndPlayMP3();
            } else {
                // help();
            }
        }



        public static void OpenAndSaveMP3() {            
            System.IO.FileStream InputFileStream = new FileStream("Input.mp3", FileMode.Open);
            System.IO.FileStream OutputFileStream = new FileStream("Output.mp3", FileMode.Create);
            int Current;
            int index;
            StringBuilder Output = new StringBuilder();            

            index = 0;
            while ((Current = InputFileStream.ReadByte()) != -1) {
                // System.Console.Write(Current + " ");                
                Output.Append(index + "," + Current + '\n');
                index++;

                OutputFileStream.WriteByte(Convert.ToByte(Current));
            }
            InputFileStream.Close();
            OutputFileStream.Close();
            System.IO.File.WriteAllText("Input.csv", Output.ToString());
        }

        public static void OpenAndSaveBMP() {
            //System.Drawing.Image Input;
            //System.Drawing.Image Output;

            //Input = System.Drawing.Image.FromFile("");

            System.IO.FileInfo FileInfo = new FileInfo("Input.bmp");
            System.IO.FileStream InputFileStream = new FileStream("Input.bmp", FileMode.Open);
            System.IO.FileStream OutputFileStream = new FileStream("Output.bmp", FileMode.Create);
            int Current;
            int index;
            StringBuilder Output = new StringBuilder();

            System.Console.WriteLine("Length: " + FileInfo.Length);

            index = 0;
            while ((Current = InputFileStream.ReadByte()) != -1) {
                // System.Console.Write(Current + " ");                
                Output.Append(index + "," + Current +'\n');
                index++;

                if (index < 54) {
                    // copy it over...
                } else {                    
                    Current = 255 - Current;
                }
                OutputFileStream.WriteByte(Convert.ToByte(Current));
            }
            InputFileStream.Close();
            OutputFileStream.Close();
            System.IO.File.WriteAllText("Input.csv", Output.ToString());   
        }

        public static void OpenStreamAndPlayMP3() {
            System.IO.FileStream InputFileStream = new FileStream("Input.wav", FileMode.Open);
            System.Media.SoundPlayer MP3Player = new System.Media.SoundPlayer( InputFileStream );

            MP3Player.PlaySync();

            InputFileStream.Close();
        }

    }
}
