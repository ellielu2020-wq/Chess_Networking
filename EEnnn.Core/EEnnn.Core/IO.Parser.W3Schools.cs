using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static EEnnn.IO.Parser.W3SchoolsParser;
using static System.Net.Mime.MediaTypeNames;

namespace EEnnn.IO.Parser {

    public delegate void W3SchoolsParserEventRaised(object sender, W3SchoolsParserEventArgs e);

    public partial class W3SchoolsParser {

        public static Boolean ParseHTMLElementReference(ref System.Data.DataTable? HTMLElementReferenceTable) {
            bool Results = false;
            String Contents;
            String Text;

            System.Data.DataRow HTMLElementReferenceRow;
            System.Text.RegularExpressions.Regex RegexTable = new System.Text.RegularExpressions.Regex(@"(<table [^>]*?>[\s\S]*?</table>)");
            System.Text.RegularExpressions.Regex RegexRow = new System.Text.RegularExpressions.Regex(@"(<tr>[\s\S]*?</tr>)");
            System.Text.RegularExpressions.Regex RegexColumn = new System.Text.RegularExpressions.Regex(@"<td[\s\S]*?>([\s\S]*?)</td>");
            System.Text.RegularExpressions.Regex RegexLink = new System.Text.RegularExpressions.Regex("<a.*? href=\"(.*?)\">(.*?)</a>");
            System.Text.RegularExpressions.MatchCollection MatchesRow;
            System.Text.RegularExpressions.MatchCollection MatchesColumn;
            System.Text.RegularExpressions.MatchCollection MatchesLink;


            if (EEnnn.Net.Http.HttpManager.GetSync("https://www.w3schools.com/tags/default.asp", out Contents) == true) {
                System.IO.File.WriteAllText("HTML Element Reference.html", Contents);

                HTMLElementReferenceTable = new System.Data.DataTable("HTMLElementReference");
                HTMLElementReferenceTable.Columns.Add("Tag", typeof(System.String));
                HTMLElementReferenceTable.Columns.Add("Description", typeof(System.String));
                HTMLElementReferenceTable.Columns.Add("Status", typeof(System.String));

                // "<table class=""w3-table-all notranslate"">(.*?)</table>"
                foreach (System.Text.RegularExpressions.Match MatchTable in RegexTable.Matches(Contents)) {
                    // System.Console.WriteLine(MatchTable.Captures.Count)
                    MatchesRow = RegexRow.Matches(MatchTable.Captures[0].Value);
                    System.Console.WriteLine(MatchesRow.Count);
                    foreach (System.Text.RegularExpressions.Match MatchRow in MatchesRow) {
                        // System.Console.WriteLine(MatchRow.Captures.Count)
                        MatchesColumn = RegexColumn.Matches(MatchRow.Captures[0].Value);
                        if ((MatchesColumn.Count == 2)) {
                            System.Console.WriteLine("Note: Found, adding...");
                            if ((RegexLink.IsMatch(MatchesColumn[0].Value) == true)) {
                                MatchesLink = RegexLink.Matches(MatchesColumn[0].Value);
                                HTMLElementReferenceRow = HTMLElementReferenceTable.NewRow();

                                Text = MatchesLink[0].Groups[2].Value;
                                Text = System.Text.RegularExpressions.Regex.Replace(Text, "&lt;", "<");
                                Text = System.Text.RegularExpressions.Regex.Replace(Text, "&gt;", ">");

                                HTMLElementReferenceRow["Tag"] = Text;
                                if ((MatchesColumn[0].Value.Contains("html5badge") == true)) {
                                    HTMLElementReferenceRow["Status"] = "html5badge";

                                    Text = MatchesColumn[1].Groups[1].Value;
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&lt;", "<");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&gt;", ">");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "\\N", "");

                                    HTMLElementReferenceRow["Description"] = Text;
                                } else if ((MatchesColumn[0].Value.Contains("notsupported") == true)) {
                                    HTMLElementReferenceRow["Status"] = "notsupported";
                                    Text = MatchesColumn[1].Groups[1].Value;
                                    Text = Text.Replace("<span class=\"deprecated\">", "");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "<a.*?>", "");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "</a>", "");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&lt;", "<");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&gt;", ">");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "\\N", "");
                                    Text = Text.Replace("<span class=\"deprecated\">", "");
                                    

                                    HTMLElementReferenceRow["Description"] = Text;
                                } else {
                                    HTMLElementReferenceRow["Status"] = "supported";

                                    Text = MatchesColumn[1].Groups[1].Value;
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&lt;", "<");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&gt;", ">");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&nbsp;", " ");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "\\N", "");

                                    HTMLElementReferenceRow["Description"] = Text;
                                }
                                HTMLElementReferenceTable.Rows.Add(HTMLElementReferenceRow);
                            } else {
                                System.Console.WriteLine("Warning: No Link found...");
                                System.Console.WriteLine(MatchRow.Captures[0].Value);
                            }
                        } else {
                            System.Console.WriteLine("Warning: Skipping...");
                            System.Console.WriteLine(MatchRow.Captures[0].Value);
                        }
                    }
                }

                // HTMLElementReferenceTable.WriteXml("HTMLElementReferenceTable.xml", False)
                HTMLElementReferenceTable.WriteXml("HTMLElementReferenceTable.xml", true);
                HTMLElementReferenceTable.WriteXmlSchema("HTMLElementReferenceTable.xsd");

                Results = true;
            } else {
                // Do nothing at this point.  Consider clearing the table?
                System.Console.WriteLine("Error: Failed to GetSync for HTML Element Reference!");
            }

            return (Results);
        }

        public static Boolean ParseCSSPropertiesReference(ref System.Data.DataTable? CSSPropertiesReferenceTable) {
            Boolean Results = false;
            System.String Contents;
            System.String Text;

            System.Data.DataRow CSSPropertiesReferenceRow;

            System.Text.RegularExpressions.Regex RegexTable = new System.Text.RegularExpressions.Regex(@"(<table [^>]*?>[\s\S]*?</table>)");
            System.Text.RegularExpressions.Regex RegexRow = new System.Text.RegularExpressions.Regex(@"(<tr>[\s\S]*?</tr>)");
            System.Text.RegularExpressions.Regex RegexColumn = new System.Text.RegularExpressions.Regex(@"<td[\s\S]*?>([\s\S]*?)</td>");
            System.Text.RegularExpressions.Regex RegexLink = new System.Text.RegularExpressions.Regex("<a.*? href=\"(.*?)\">(.*?)</a>");
            System.Text.RegularExpressions.MatchCollection MatchesRow;
            System.Text.RegularExpressions.MatchCollection MatchesColumn;
            System.Text.RegularExpressions.MatchCollection MatchesLink;

            if (EEnnn.Net.Http.HttpManager.GetSync("https://www.w3schools.com/cssref/default.asp", out Contents) == true) {
                System.IO.File.WriteAllText("CSS Properties Reference.html", Contents);

                CSSPropertiesReferenceTable = new System.Data.DataTable("CSSPropertiesReference");
                CSSPropertiesReferenceTable.Columns.Add("Tag", typeof(System.String));
                CSSPropertiesReferenceTable.Columns.Add("Description", typeof(System.String));
                CSSPropertiesReferenceTable.Columns.Add("Status", typeof(System.String));

                // "<table class=""w3-table-all notranslate"">(.*?)</table>"
                foreach (System.Text.RegularExpressions.Match MatchTable in RegexTable.Matches(Contents)) {
                    // System.Console.WriteLine(MatchTable.Captures.Count)
                    MatchesRow = RegexRow.Matches(MatchTable.Captures[0].Value);
                    System.Console.WriteLine(MatchesRow.Count);
                    foreach (System.Text.RegularExpressions.Match MatchRow in MatchesRow) {
                        // System.Console.WriteLine(MatchRow.Captures.Count)
                        MatchesColumn = RegexColumn.Matches(MatchRow.Captures[0].Value);
                        if ((MatchesColumn.Count == 2)) {
                            System.Console.WriteLine("Note: Found, adding...");
                            if ((RegexLink.IsMatch(MatchesColumn[0].Value) == true)) {
                                MatchesLink = RegexLink.Matches(MatchesColumn[0].Value);
                                CSSPropertiesReferenceRow = CSSPropertiesReferenceTable.NewRow();

                                Text = MatchesLink[0].Groups[2].Value;
                                Text = System.Text.RegularExpressions.Regex.Replace(Text, "&lt;", "<");
                                Text = System.Text.RegularExpressions.Regex.Replace(Text, "&gt;", ">");

                                CSSPropertiesReferenceRow["Tag"] = Text;
                                if ((MatchesColumn[0].Value.Contains("html5badge") == true)) {
                                    CSSPropertiesReferenceRow["Status"] = "html5badge";

                                    Text = MatchesColumn[1].Groups[1].Value;
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&lt;", "<");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&gt;", ">");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "\\N", "");

                                    CSSPropertiesReferenceRow["Description"] = Text;
                                } else if ((MatchesColumn[0].Value.Contains("notsupported") == true)) {
                                    CSSPropertiesReferenceRow["Status"] = "notsupported";
                                    Text = MatchesColumn[1].Groups[1].Value;
                                    Text = Text.Replace("<span class=\"deprecated\">", "");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "<a.*?>", "");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "</a>", "");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&lt;", "<");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&gt;", ">");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "\\N", "");
                                    Text = Text.Replace("<span class=\"deprecated\">", "");

                                    CSSPropertiesReferenceRow["Description"] = Text;
                                } else {
                                    CSSPropertiesReferenceRow["Status"] = "supported";

                                    Text = MatchesColumn[1].Groups[1].Value;
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&lt;", "<");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&gt;", ">");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&nbsp;", " ");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "\\N", "");

                                    CSSPropertiesReferenceRow["Description"] = Text;
                                }
                                CSSPropertiesReferenceTable.Rows.Add(CSSPropertiesReferenceRow);
                            } else {
                                System.Console.WriteLine("Warning: No Link found...");
                                System.Console.WriteLine(MatchRow.Captures[0].Value);
                            }
                        } else {
                            System.Console.WriteLine("Warning: Skipping...");
                            System.Console.WriteLine(MatchRow.Captures[0].Value);
                        }
                    }
                }

                // CSSPropertiesReferenceTable.WriteXml("CSSPropertiesReferenceTable.xml", False)
                CSSPropertiesReferenceTable.WriteXml("CSSPropertiesReferenceTable.xml", true);
                CSSPropertiesReferenceTable.WriteXmlSchema("CSSPropertiesReferenceTable.xsd");

                Results = true;
            } else {
                // Do nothing at this point.  Consider clearing the table?
                System.Console.WriteLine("Error: Failed to GetSync for CSS Properties Reference!");
            }

            return (Results);
        }

        public static Boolean GenerateHTMLElementReferenceQuiz(System.Data.DataTable HTMLElementReferenceTable, int OptionCount, ref System.Data.DataTable? HTMLElementQuizTable) {
            Boolean Results = false;
            UInt16 OptionToAdd;
            HashSet<UInt16> Options = new HashSet<UInt16>();
            Random RNG = new Random();
            System.Text.StringBuilder Output = new System.Text.StringBuilder();

            if (HTMLElementReferenceTable is null) {
                System.Console.WriteLine("Error: No HTMLElementReferenceTable was provided!");
            } else if ((HTMLElementReferenceTable.Columns.Contains("tag") == false) ||
                 (HTMLElementReferenceTable.Columns.Contains("description") == false) ||
                 (HTMLElementReferenceTable.Columns.Contains("status") == false)) {
                System.Console.WriteLine("Error: No valid HTMLElementReferenceTable was provided!");
            } else if (OptionCount <= 0) {
                System.Console.WriteLine("Error: No valid OptionCount was provided!");
            } else {
                HTMLElementQuizTable = new System.Data.DataTable("HTMLElementQuiz");
                HTMLElementQuizTable.Columns.Add("Tag", typeof(System.String));
                HTMLElementQuizTable.Columns.Add("Description", typeof(System.String));
                HTMLElementQuizTable.Columns.Add("Status", typeof(System.String));

                foreach (System.Data.DataRow HTMLElementReferenceRow in HTMLElementReferenceTable.Rows) {
                    if ((HTMLElementReferenceRow["Status"].ToString() == "supported")) {
                        HTMLElementQuizTable.ImportRow(HTMLElementReferenceRow);
                    } else {
                        System.Console.WriteLine("Note: Not including row in export.  Tag: " + HTMLElementReferenceRow["tag"].ToString());
                    }
                }
                HTMLElementQuizTable.WriteXml("HTMLElementReferenceQuizTable.xml", true);

                // Output.Append("<?xml version=""1.0"" encoding=""UTF-8""?>" & vbCrLf)
                // Output.Append("<items>" & vbCrLf)
                // Output.Append("<version>1</version>" & vbCr)

                for (System.UInt16 Index = 0; Index <= HTMLElementQuizTable.Rows.Count - 1; Index++) {
                    Options.Clear();
                    Options.Add(Index);


                    // Output.Append("<item>" & vbCrLf)
                    // Output.Append("<type>MC</type>" & vbCrLf)
                    // Output.Append("<wording>What is the " & HTMLElementQuizTable.Rows(Index).Item("Tag").ToString.Replace("<", "&lt;").Replace(">", "&gt;") & " used for?</wording>" & vbCrLf)
                    // Output.Append("<answers>" & vbCrLf)
                    // Output.Append("<answer index=""1"">" & HTMLElementQuizTable.Rows(Index).Item("Description").ToString.Replace("<", "&lt;").Replace(">", "&gt;") & "</answer>" & vbCrLf)

                    Output.Append("Title: HTML Element Reference #" + (Index + 1).ToString().PadLeft(3, '0') + Environment.NewLine);
                    Output.Append((Index + 1) + ") What is the " + HTMLElementQuizTable.Rows[Index]["Tag"].ToString() + " tag used for?" + Environment.NewLine);
                    Output.Append("*a. " + HTMLElementQuizTable.Rows[Index]["Description"].ToString() + Environment.NewLine);
                    // Output.Append("@ Correct!" & vbCrLf)

                    while ((Options.Count < OptionCount)) {
                        OptionToAdd = (ushort)RNG.Next(0, HTMLElementQuizTable.Rows.Count);
                        if ((Options.Add(OptionToAdd) == true))
                            // Output.Append("<answer index=""" & Options.Count & """>" & HTMLElementQuizTable.Rows(OptionToAdd).Item("Description").ToString.Replace("<", "&lt;").Replace(">", "&gt;") & "</answer>" & vbCrLf)
                            Output.Append(Strings.Chr(Options.Count + 96) + ". " + HTMLElementQuizTable.Rows[OptionToAdd]["Description"].ToString() + Environment.NewLine);
                        else {
                        }
                    }
                }
                // Output.Append("</items>" & vbCrLf)

                // System.IO.File.WriteAllText("Export.xml", Output.ToString)
                System.IO.File.WriteAllText("HTML.Element.Reference.Export.txt", Output.ToString());

                Results = true;
            }

            return (Results);
        }        

        public static Boolean GenerateCSSPropertiesReferenceQuiz(System.Data.DataTable CSSPropertiesReferenceTable, int OptionCount, ref System.Data.DataTable? CSSPropertiesQuizTable) {
            Boolean Results = false;

            // UInt16 OptionCount = 6;
            UInt16 OptionToAdd;
            HashSet<UInt16> Options = new HashSet<UInt16>();
            Random RNG = new Random();
            System.Text.StringBuilder Output = new System.Text.StringBuilder();

            if (CSSPropertiesReferenceTable is null) {
                System.Console.WriteLine("Error: No valid CSSPropertiesReferenceTable was provided!");
            } else if ((CSSPropertiesReferenceTable.Columns.Contains("Tag") == false) ||
                (CSSPropertiesReferenceTable.Columns.Contains("Description") == false) ||
                (CSSPropertiesReferenceTable.Columns.Contains("Status") == false)) {
                System.Console.WriteLine("Error: No valid CSSPropertiesReferenceTable was provided!");
            } else if (OptionCount <= 0) {
                System.Console.WriteLine("Error: No valid OptionCount was provided!");
            } else {
                // System.Data.DataTable CSSPropertiesQuizTable = new System.Data.DataTable("CSSPropertiesQuiz");
                CSSPropertiesQuizTable = new System.Data.DataTable("CSSPropertiesQuiz");
                CSSPropertiesQuizTable.Columns.Add("Tag", typeof(System.String));
                CSSPropertiesQuizTable.Columns.Add("Description", typeof(System.String));
                CSSPropertiesQuizTable.Columns.Add("Status", typeof(System.String));

                foreach (System.Data.DataRow CSSPropertiesReferenceRow in CSSPropertiesReferenceTable.Rows) {
                    if ((CSSPropertiesReferenceRow["Status"].ToString() == "supported")) {
                        CSSPropertiesQuizTable.Rows.Add(CSSPropertiesReferenceRow.ItemArray);
                    } else {
                        System.Console.WriteLine("Note: Not including row in export.  Tag: " + CSSPropertiesReferenceRow["Tag"].ToString());
                    }
                }
                CSSPropertiesQuizTable.WriteXml("CSSPropertiesQuizTable.xml", true);

                for (System.UInt16 Index = 0; Index <= CSSPropertiesQuizTable.Rows.Count - 1; Index++) {
                    Options.Clear();
                    Options.Add(Index);

                    Output.Append("Title: CSS Properties Reference #" + (Index + 1).ToString().PadLeft(3, '0') + Environment.NewLine);
                    Output.Append((Index + 1) + ") What is the " + CSSPropertiesQuizTable.Rows[Index]["Tag"].ToString() + " property used for?" + Environment.NewLine);
                    Output.Append("*a. " + CSSPropertiesQuizTable.Rows[Index]["Description"].ToString() + Environment.NewLine);

                    while ((Options.Count < OptionCount)) {
                        OptionToAdd = (ushort)RNG.Next(0, CSSPropertiesQuizTable.Rows.Count);
                        if ((Options.Add(OptionToAdd) == true))
                            // Output.Append("<answer index=""" & Options.Count & """>" & CSSPropertiesQuizTable.Rows(OptionToAdd).Item("Description").ToString.Replace("<", "&lt;").Replace(">", "&gt;") & "</answer>" & vbCrLf)
                            Output.Append(Strings.Chr(Options.Count + 96) + ". " + CSSPropertiesQuizTable.Rows[OptionToAdd]["Description"].ToString() + Environment.NewLine);
                        else {
                        }
                    }
                }
                System.IO.File.WriteAllText("CSS.Properties.Reference.Export.txt", Output.ToString());

                Results = true;
            }


            return (Results);
        }

    }

    public sealed class W3SchoolsParserEventArgs : EventArgs {

        private String metadata;
        private String data;

        public string Metadata { get => metadata; }
        public String Data { get => data; }

        public W3SchoolsParserEventArgs(String metadata, String data) {
            this.metadata = metadata;
            this.data = data;
        }

    }
}
