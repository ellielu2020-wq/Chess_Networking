using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

// TODO: Need to upgrade with events and possibly async

namespace EEnnn.Net.Http {
    public class HttpManager {

        public static System.String GetFilename(System.String Title, System.String Extension) {
            System.String Filename = "";
            System.String[] Illegals = { "\\", "/", ":", "*", "?", "\"", "<", ">", "|", "%E2%80%93" }; // consider getting this from an input file...

            if ((Title.Length > 0) && (Extension.Length > 0)) {
                Filename = Title;
                foreach (System.String Illegal in Illegals) {
                    if (Filename.Contains(Illegal) == true) {
                        Filename = Filename.Replace(Illegal, "_");
                    }
                }
                Filename = Filename + "." + Extension;
            } else {
                Filename = "";
            }
            return (Filename);
        }

        public static bool GetSync(System.String GetUrl, System.String UserAgent, out System.String ResponseString) {
            bool Results = false;
            System.Net.Http.HttpClient HttpClient;
            System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage> ResponseTask;
            // Ex: "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/141.0.0.0 Safari/537.36"

            ResponseString = "";

            if ((GetUrl == null) || (GetUrl.Length == 0)) {
                System.Console.WriteLine("Error: Invalid GetUrl!");
            } else if ((UserAgent == null) || (UserAgent.Length == 0)) {
                System.Console.WriteLine("Error: Invalid UserAgent!");
            } else {
                try {
                    System.Console.WriteLine("GetSync on " + GetUrl);

                    HttpClient = new System.Net.Http.HttpClient();
                    // HttpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                    // HttpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                    HttpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("text/html"));
                    HttpClient.DefaultRequestHeaders.UserAgent.TryParseAdd(UserAgent);

                    ResponseTask = HttpClient.GetAsync(GetUrl);
                    ResponseTask.Wait();

                    if (ResponseTask.Status == TaskStatus.RanToCompletion) {
                        ResponseString = new StreamReader(ResponseTask.Result.Content.ReadAsStream()).ReadToEnd();
                        // TODO: Need to have a lock or alternate file name...
                        // System.IO.File.WriteAllText("GetSync.html", ResponseString);
                        Results = true;
                    } else {
                        // handled by defaults
                        System.Console.WriteLine("Error: Something wrong with the GetAsync!");
                        System.Console.WriteLine(ResponseTask.Result.ToString());
                    }
                } catch (Exception ex) {
                    System.Console.WriteLine(ex.ToString());
                }
            }
            return (Results);
        }

        public static bool GetSync(System.String GetUrl, out System.String ResponseString) {
            bool Results = false;
            System.Net.Http.HttpClient HttpClient;
            System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage> ResponseTask;

            ResponseString = "";

            if (( GetUrl == null) || (GetUrl.Length == 0)) {
                System.Console.WriteLine("Error: Invalid GetUrl!");
            } else {
                try {
                    System.Console.WriteLine("GetSync on " + GetUrl);

                    HttpClient = new System.Net.Http.HttpClient();
                    // HttpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                    // HttpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                    HttpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("text/html"));

                    ResponseTask = HttpClient.GetAsync(GetUrl);
                    ResponseTask.Wait();

                    if (ResponseTask.Status == TaskStatus.RanToCompletion) {
                        ResponseString = new StreamReader(ResponseTask.Result.Content.ReadAsStream()).ReadToEnd();
                        // TODO: Need to have a lock or alternate file name...
                        // System.IO.File.WriteAllText("GetSync.html", ResponseString);
                        Results = true;
                    } else {
                        // handled by defaults
                        System.Console.WriteLine("Error: Something wrong with the GetAsync!");
                        System.Console.WriteLine(ResponseTask.Result.ToString());
                    }
                } catch (Exception ex) {
                    System.Console.WriteLine(ex.ToString());
                }
            }
            return (Results);
        }

        public static bool GetSync(System.String GetUrl, System.String MediaType, System.String Token, out System.String ResponseString ) {
            bool Results = false;
            System.Net.Http.HttpClient HttpClient;
            System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage> ResponseTask;

            ResponseString = "";

            if ((GetUrl == null) || (GetUrl.Length == 0)) {
                System.Console.WriteLine("Error: Invalid GetUrl!");
            } else {
                try {
                    System.Console.WriteLine("GetSync on " + GetUrl);

                    HttpClient = new System.Net.Http.HttpClient();
                    HttpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);
                    // HttpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                    // HttpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("text/html"));
                    HttpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue( MediaType));

                    ResponseTask = HttpClient.GetAsync(GetUrl);
                    ResponseTask.Wait();

                    if (ResponseTask.Status == TaskStatus.RanToCompletion) {
                        ResponseString = new StreamReader(ResponseTask.Result.Content.ReadAsStream()).ReadToEnd();
                        // TODO: Need to have a lock or alternate file name...
                        // System.IO.File.WriteAllText("GetSync.html", ResponseString);
                        Results = true;
                    } else {
                        // handled by defaults
                        System.Console.WriteLine("Error: Something wrong with the GetAsync!");
                        System.Console.WriteLine(ResponseTask.Result.ToString());
                    }
                } catch (Exception ex) {
                    System.Console.WriteLine(ex.ToString());
                }
            }
            return (Results);
        }

        public static bool PostSync(System.String PostUrl, System.String UserAgent, System.Net.Http.HttpContent Content, out System.String ResponseString) {
            bool Results = false;
            System.Net.Http.HttpClient HttpClient;
            System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage> ResponseTask;

            ResponseString = "";

            if ((PostUrl == null) || (PostUrl.Length == 0)) {
                System.Console.WriteLine("Error: Invalid PostUrl!");
            } else if ((UserAgent == null) || (UserAgent.Length == 0)) {
                System.Console.WriteLine("Error: Invalid UserAgent!");
            } else {
                try {
                    HttpClient = new System.Net.Http.HttpClient();
                    // HttpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);
                    HttpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("text/html"));
                    HttpClient.DefaultRequestHeaders.UserAgent.TryParseAdd(UserAgent);

                    ResponseTask = HttpClient.PostAsync(PostUrl, Content);
                    ResponseTask.Wait();

                    if (ResponseTask.Status == TaskStatus.RanToCompletion) {
                        ResponseString = new StreamReader(ResponseTask.Result.Content.ReadAsStream()).ReadToEnd();
                        // TODO: Need to have a lock or alternate file name...
                        // System.IO.File.WriteAllText("GetSync.html", ResponseString);
                        Results = true;
                    } else {
                        // handled by defaults
                        System.Console.WriteLine("Error: Something wrong with the PostAsync!");
                        System.Console.WriteLine(ResponseTask.Result.ToString());
                    }
                } catch (Exception ex) {
                    System.Console.WriteLine(ex.ToString());
                }
            }

            return (Results);
        }

        public static bool PostSync(System.String PostUrl, System.Net.Http.HttpContent Content, out System.String ResponseString) {
            bool Results = false;
            System.Net.Http.HttpClient HttpClient;
            System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage> ResponseTask;

            ResponseString = "";

            if ((PostUrl == null) || (PostUrl.Length == 0)) {
                System.Console.WriteLine("Error: Invalid PostUrl!");
            } else {
                try {
                    HttpClient = new System.Net.Http.HttpClient();
                    // HttpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);
                    HttpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("text/html"));

                    ResponseTask = HttpClient.PostAsync(PostUrl, Content);
                    ResponseTask.Wait();

                    if (ResponseTask.Status == TaskStatus.RanToCompletion) {
                        ResponseString = new StreamReader(ResponseTask.Result.Content.ReadAsStream()).ReadToEnd();
                        // TODO: Need to have a lock or alternate file name...
                        // System.IO.File.WriteAllText("GetSync.html", ResponseString);
                        Results = true;
                    } else {
                        // handled by defaults
                        System.Console.WriteLine("Error: Something wrong with the PostAsync!");
                        System.Console.WriteLine(ResponseTask.Result.ToString());
                    }
                } catch (Exception ex) {
                    System.Console.WriteLine(ex.ToString());
                }
            }

            return (Results);
        }

        public static bool PostSync(System.String PostUrl, System.Net.Http.HttpContent Content, System.String MediaType, System.String Token, out System.String ResponseString) {
            bool Results = false;
            System.Net.Http.HttpClient HttpClient;
            System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage> ResponseTask;

            ResponseString = "";

            if ((PostUrl == null) || (PostUrl.Length == 0)) {
                System.Console.WriteLine("Error: Invalid PostUrl!");
            } else {
                try {
                    HttpClient = new System.Net.Http.HttpClient();
                    HttpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);
                    HttpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(MediaType));                    

                    System.Console.WriteLine( Content.ToString() );

                    ResponseTask = HttpClient.PostAsync(PostUrl, Content);
                    ResponseTask.Wait();

                    if (ResponseTask.Status == TaskStatus.RanToCompletion) {
                        ResponseString = new StreamReader(ResponseTask.Result.Content.ReadAsStream()).ReadToEnd();
                        // TODO: Need to have a lock or alternate file name...
                        // System.IO.File.WriteAllText("PostSync.html", ResponseString);
                        Results = true;
                    } else {
                        // handled by defaults
                        System.Console.WriteLine("Error: Something wrong with the GetAsync!");
                        System.Console.WriteLine(ResponseTask.Result.ToString());
                    }
                } catch (Exception ex) {
                    System.Console.WriteLine(ex.ToString());
                }
            }

            return (Results);
        }

        public static bool DeleteSync(System.String DeleteUrl, out System.String ResponseString) {
            bool Results = false;
            System.Net.Http.HttpClient HttpClient;
            System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage> ResponseTask;

            ResponseString = "";

            if ((DeleteUrl == null ) || (DeleteUrl.Length == 0 )) {
                System.Console.WriteLine("Error: Invalid DeleteUrl!");
            } else  {
                HttpClient = new System.Net.Http.HttpClient();
                // HttpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);
                HttpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("text/html"));

                ResponseTask = HttpClient.DeleteAsync(DeleteUrl);
                ResponseTask.Wait();

                if (ResponseTask.Status == TaskStatus.RanToCompletion) {
                    ResponseString = new StreamReader(ResponseTask.Result.Content.ReadAsStream()).ReadToEnd();
                    System.IO.File.WriteAllText("DeleteSync.json", ResponseString);
                    Results = true;
                } else {
                    // handled by defaults
                    System.Console.WriteLine("Error: Something wrong with the DeleteAsync!");
                    System.Console.WriteLine(ResponseTask.Result.ToString());
                }
            }

            return (Results);
        }

        public static bool DeleteSync(System.String DeleteUrl, System.String MediaType, System.String Token, out System.String ResponseString) {
            bool Results = false;
            System.Net.Http.HttpClient HttpClient;
            System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage> ResponseTask;

            ResponseString = "";

            if ((DeleteUrl == null) || (DeleteUrl.Length == 0)) {
                System.Console.WriteLine("Error: Invalid DeleteUrl!");
            } else {
                HttpClient = new System.Net.Http.HttpClient();
                HttpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);
                HttpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(MediaType));

                ResponseTask = HttpClient.DeleteAsync(DeleteUrl);
                ResponseTask.Wait();

                if (ResponseTask.Status == TaskStatus.RanToCompletion) {
                    ResponseString = new StreamReader(ResponseTask.Result.Content.ReadAsStream()).ReadToEnd();
                    System.IO.File.WriteAllText("DeleteSync.json", ResponseString);
                    Results = true;
                } else {
                    // handled by defaults
                    System.Console.WriteLine("Error: Something wrong with the DeleteAsync!");
                    System.Console.WriteLine(ResponseTask.Result.ToString());
                }
            }


            return (Results);
        }

    }
}

