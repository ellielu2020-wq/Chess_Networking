using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace EEnnn.IO.Parser {
    public partial class W3SchoolsParser {

        public static Boolean ParsePHPArrayFunctions(ref System.Data.DataTable? PHPArrayFunctionsTable) {
            bool Results = false;
            String Contents;
            String Text;

            System.Data.DataRow PHPArrayFunctionsRow;
            System.Text.RegularExpressions.Regex RegexTable = new System.Text.RegularExpressions.Regex(@"(<table [^>]*?>[\s\S]*?</table>)");
            System.Text.RegularExpressions.Regex RegexRow = new System.Text.RegularExpressions.Regex(@"(<tr>[\s\S]*?</tr>)");
            System.Text.RegularExpressions.Regex RegexColumn = new System.Text.RegularExpressions.Regex(@"<td[\s\S]*?>([\s\S]*?)</td>");
            System.Text.RegularExpressions.Regex RegexLink = new System.Text.RegularExpressions.Regex("<a.*? href=\"(.*?)\">(.*?)</a>");
            System.Text.RegularExpressions.MatchCollection MatchesRow;
            System.Text.RegularExpressions.MatchCollection MatchesColumn;
            System.Text.RegularExpressions.MatchCollection MatchesLink;

            if (EEnnn.Net.Http.HttpManager.GetSync("https://www.w3schools.com/php/php_ref_array.asp", out Contents) == true) {
                System.IO.File.WriteAllText("PHP Array Functions.html", Contents);

                PHPArrayFunctionsTable = new System.Data.DataTable("PHPArrayFunctions");
                PHPArrayFunctionsTable.Columns.Add("Function", typeof(System.String));
                PHPArrayFunctionsTable.Columns.Add("Description", typeof(System.String));
                PHPArrayFunctionsTable.Columns.Add("Status", typeof(System.String));

                foreach (System.Text.RegularExpressions.Match MatchTable in RegexTable.Matches(Contents)) {
                    MatchesRow = RegexRow.Matches(MatchTable.Captures[0].Value);
                    System.Console.WriteLine(MatchesRow.Count);
                    foreach (System.Text.RegularExpressions.Match MatchRow in MatchesRow) {
                        MatchesColumn = RegexColumn.Matches(MatchRow.Captures[0].Value);
                        if ((MatchesColumn.Count == 2)) {
                            System.Console.WriteLine("Note: Found, adding...");
                            if ((RegexLink.IsMatch(MatchesColumn[0].Value) == true)) {
                                MatchesLink = RegexLink.Matches(MatchesColumn[0].Value);
                                PHPArrayFunctionsRow = PHPArrayFunctionsTable.NewRow();

                                Text = MatchesLink[0].Groups[2].Value;
                                // Text = System.Text.RegularExpressions.Regex.Replace(Text, "&lt;", "<");
                                // Text = System.Text.RegularExpressions.Regex.Replace(Text, "&gt;", ">");

                                PHPArrayFunctionsRow["Function"] = Text;
                                if ((MatchesColumn[1].Value.Contains("deprecated") == true)) {
                                    PHPArrayFunctionsRow["Status"] = "deprecated";
                                    Text = MatchesColumn[1].Groups[1].Value;
                                    Text = Text.Replace("<span class=\"deprecated\">", "");
                                    Text = Text.Replace("</span>", "");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "<a.*?>", "");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "</a>", "");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&lt;", "<");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&gt;", ">");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "\\N", "");
                                    PHPArrayFunctionsRow["Description"] = Text;
                                } else {
                                    PHPArrayFunctionsRow["Status"] = "supported";
                                    Text = MatchesColumn[1].Groups[1].Value;
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&lt;", "<");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&gt;", ">");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "&nbsp;", " ");
                                    Text = System.Text.RegularExpressions.Regex.Replace(Text, "\\N", "");
                                    PHPArrayFunctionsRow["Description"] = Text;
                                }

                                PHPArrayFunctionsTable.Rows.Add(PHPArrayFunctionsRow);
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

                PHPArrayFunctionsTable.WriteXml("PHPArrayFunctionsTable.xml", true);
                PHPArrayFunctionsTable.WriteXmlSchema("PHPArrayFunctionsTable.xsd");

                Results = true;
            } else {
                // Do nothing at this point.  Consider clearing the table?
                System.Console.WriteLine("Error: Failed to GetSync for PHP Array Functions!");
            }

            return (Results);
        }

        public static Boolean GeneratePHPArrayFunctionsQuiz(System.Data.DataTable PHPArrayFunctionsTable, int OptionCount, ref System.Data.DataTable? PHPArrayFunctionsQuizTable) {
            Boolean Results = false;
            UInt16 OptionToAdd;
            HashSet<UInt16> Options = new HashSet<UInt16>();
            Random RNG = new Random();
            System.Text.StringBuilder Output = new System.Text.StringBuilder();

            if (PHPArrayFunctionsTable is null) {
                System.Console.WriteLine("Error: No valid PHPArrayFunctionsTable was provided!");
            } else if ((PHPArrayFunctionsTable.Columns.Contains("Function") == false) ||
                (PHPArrayFunctionsTable.Columns.Contains("Description") == false) ||
                (PHPArrayFunctionsTable.Columns.Contains("Status") == false)) {
                System.Console.WriteLine("Error: No valid PHPArrayFunctionsTable was provided!");
            } else if (OptionCount <= 0) {
                System.Console.WriteLine("Error: No valid OptionCount was provided!");
            } else {
                PHPArrayFunctionsQuizTable = new System.Data.DataTable("PHPArrayFunctionsQuizTable");
                PHPArrayFunctionsQuizTable.Columns.Add("Function", typeof(System.String));
                PHPArrayFunctionsQuizTable.Columns.Add("Description", typeof(System.String));
                PHPArrayFunctionsQuizTable.Columns.Add("Status", typeof(System.String));

                foreach (System.Data.DataRow PHPArrayFunctionsRow in PHPArrayFunctionsTable.Rows) {
                    if ((PHPArrayFunctionsRow["Status"].ToString() == "supported")) {
                        PHPArrayFunctionsQuizTable.Rows.Add(PHPArrayFunctionsRow.ItemArray);
                    } else {
                        System.Console.WriteLine("Note: Not including row in export.  Function: " + PHPArrayFunctionsRow["Function"].ToString());
                    }
                }
                PHPArrayFunctionsTable.WriteXml("PHPArrayFunctionsQuizTable.xml", true);

                for (System.UInt16 Index = 0; Index <= PHPArrayFunctionsQuizTable.Rows.Count - 1; Index++) {
                    Options.Clear();
                    Options.Add(Index);

                    Output.Append("Title: PHP Array Functions #" + (Index + 1).ToString().PadLeft(3, '0') + Environment.NewLine);
                    Output.Append((Index + 1) + ") What is the " + PHPArrayFunctionsQuizTable.Rows[Index]["Function"].ToString() + " function used for?" + Environment.NewLine);
                    Output.Append("*a. " + PHPArrayFunctionsQuizTable.Rows[Index]["Description"].ToString() + Environment.NewLine);

                    while ((Options.Count < OptionCount)) {
                        OptionToAdd = (ushort)RNG.Next(0, PHPArrayFunctionsQuizTable.Rows.Count);
                        if ((Options.Add(OptionToAdd) == true))
                            // Output.Append("<answer index=""" & Options.Count & """>" & PHPArrayFunctionsQuizTable.Rows(OptionToAdd).Item("Description").ToString.Replace("<", "&lt;").Replace(">", "&gt;") & "</answer>" & vbCrLf)
                            Output.Append(Strings.Chr(Options.Count + 96) + ". " + PHPArrayFunctionsQuizTable.Rows[OptionToAdd]["Description"].ToString() + Environment.NewLine);
                        else {
                        }
                    }
                }
                System.IO.File.WriteAllText("PHP.Array.Functions.Export.txt", Output.ToString());

                Results = true;
            }

            return (Results);
        }
    
    
    }
}
