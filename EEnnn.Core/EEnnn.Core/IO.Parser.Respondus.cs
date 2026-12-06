using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EEnnn.IO.Parser {
    public partial class RespondusParser {

        public static Boolean GenerateMultipleChoiceQuiz(System.Data.DataTable SourceTable, String TitleFormat, String QuestionFormat, int OptionCount, ref System.Data.DataTable? QuizTable) {
            Boolean Results = false;

            UInt16 OptionToAdd;
            HashSet<UInt16> Options = new HashSet<UInt16>();
            Random RNG = new Random();
            System.Data.DataRow QuizRow;
            System.Text.StringBuilder Output = new System.Text.StringBuilder();

            if (SourceTable is null) {
                System.Console.WriteLine("Error: No valid SourceTable was provided!");
            } else if ((SourceTable.Columns.Contains("Name") == false) ||
                (SourceTable.Columns.Contains("Description") == false)) {
                System.Console.WriteLine("Error: No valid SourceTable was provided!");
            } else if (OptionCount <= 0) {
                System.Console.WriteLine("Error: No valid OptionCount was provided!");
            } else if (OptionCount > SourceTable.Rows.Count) {
                System.Console.WriteLine("Error: To few rows in SourceTable to support OptionCount!");
            } else {
                // Technically these are "nice" but not required.
                if ((TitleFormat == null) || (TitleFormat.Length == 0)) {
                    TitleFormat = "Title: Question #%d";
                }
                if ((QuestionFormat == null) || (QuestionFormat.Length == 0)) {
                    QuestionFormat = "%d) What is the best description of '%s'?";
                }

                QuizTable = new System.Data.DataTable( SourceTable.TableName + "Quiz");
                QuizTable.Columns.Add("Title", typeof(System.String));
                QuizTable.Columns.Add("Question", typeof(System.String));
                QuizTable.Columns.Add("CorrectAnswer", typeof(System.String));
                for (int i = 1; i < OptionCount; i++) {
                    QuizTable.Columns.Add("IncorrectAnswers" + (i).ToString("00"));
                }

                foreach (System.Data.DataColumn Column in QuizTable.Columns) {
                    System.Console.WriteLine(Column.ColumnName);
                }

                String Title = "";
                String Question = "";
                String CorrectAnswer = "";
                int IncorrectAnswersIndex = 0;

                for (System.UInt16 Index = 0; Index <= SourceTable.Rows.Count - 1; Index++) {
                    Options.Clear();
                    Options.Add(Index);
                    IncorrectAnswersIndex = 0;

                    // Note: Tried String interpolation, literals, and formatting.  None worked well consistently/easily with console and multiple inputs
                    // Try again later?
                    // Output.AppendFormat(TitleFormat, (Index + 1).ToString().PadLeft(3, '0') + Environment.NewLine);
                    // Output.AppendFormat(TitleFormat, (Index + 1).ToString("000") + Environment.NewLine);
                    // Output.AppendFormat((Index + 1) + ")" + QuestionFormat, SourceTable.Rows[Index]["Name"].ToString() + Environment.NewLine);
                    // Output.AppendFormat(QuestionFormat, (Index + 1).ToString(), SourceTable.Rows[Index]["Name"].ToString()).Append(Environment.NewLine);                   
                    //Output.AppendFormat(QuestionFormat.ToString());
                    // System.Console.WriteLine(QuestionFormat.ToString());

                    QuizRow = QuizTable.NewRow();

                    Title = TitleFormat.Replace("%d", (Index + 1).ToString("000"));
                    Question = QuestionFormat.Replace("%d", (Index + 1).ToString()).Replace("%s",SourceTable.Rows[Index]["Name"].ToString());
                    CorrectAnswer = SourceTable.Rows[Index]["Description"].ToString(); //.Replace("\\N","");

                    System.Console.WriteLine(Title);

                    Output.Append(Title + Environment.NewLine);
                    Output.Append(Question + Environment.NewLine);
                    Output.Append("*a. " + CorrectAnswer + Environment.NewLine);

                    QuizRow["Title"] = Title;
                    QuizRow["Question"] = Question;
                    QuizRow["CorrectAnswer"] = CorrectAnswer;

                    while ((Options.Count < OptionCount)) {
                        OptionToAdd = (ushort)RNG.Next(0, SourceTable.Rows.Count);
                        if ((Options.Add(OptionToAdd) == true)) {
                            IncorrectAnswersIndex++;

                            Output.Append(Strings.Chr(Options.Count + 96) + ". " + SourceTable.Rows[OptionToAdd]["Description"].ToString() + Environment.NewLine);
                            QuizRow["IncorrectAnswers" + (IncorrectAnswersIndex).ToString("00")] = SourceTable.Rows[OptionToAdd]["Description"].ToString();
                        }
                    }

                    QuizTable.Rows.Add(QuizRow);
                }

                System.IO.File.WriteAllText( QuizTable.TableName + ".Export.txt", Output.ToString());
                QuizTable.WriteXml(QuizTable.TableName + ".xml");
                QuizTable.WriteXmlSchema(QuizTable.TableName + ".xsd");

                Results = true;
            }

                
            return (Results);
        }


    }
}
