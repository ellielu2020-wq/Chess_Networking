using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EEnnn.Data {
    public class DataTable {

        public static Boolean ParseCSV(String Contents, Boolean DataContainsCommas, ref System.Data.DataTable? ResultsTable) {
            Boolean Results = false;
            int ColumnCount = 0;
            int RowCount = 0 ;
            String[] Lines;
            String[] Chunks;
            System.Data.DataColumn ResultsColumn;
            System.Data.DataRow ResultsRow;

            // Notes: Expected to 1+ rows/lines with 1+ columns
            if ((Contents == null) || (Contents.Length == 0)) {
                System.Console.WriteLine("Error: No valid Contents!");
            } else {
                if (DataContainsCommas == true) {
                    System.Console.WriteLine("Warning: Not yet implemented!");
                    Results = false;
                } else {
                    ResultsTable = new System.Data.DataTable("ResultsTable");
                    Lines = Contents.Split(Environment.NewLine);
                    foreach (String Line in Lines) {
                        if (Lines.Length > 0) {
                            Chunks = Line.Split(",");                            
                            if (RowCount == 0) {
                                // Note: Add columns as Strings.  May consider a smarter importer later by "trying" the type
                                ColumnCount = Chunks.Length;
                                for (int i = 0; i < ColumnCount; i++) {
                                    ResultsColumn = new System.Data.DataColumn(("Col" + i.ToString()), typeof(String));
                                    ResultsColumn.DefaultValue = "";
                                    ResultsTable.Columns.Add( ResultsColumn );
                                }
                            }
                            RowCount++;

                            if (ColumnCount != Chunks.Length) {
                                System.Console.WriteLine("Warning: Skipping row {0} because of inconsistent column count {1}!", RowCount, Chunks.Length);
                            } else {
                                ResultsRow = ResultsTable.NewRow();
                                for (int i = 0; i < ColumnCount; i++ ) {
                                    ResultsRow[("Col" + i.ToString())] = Chunks[i].Trim();
                                }
                                ResultsTable.Rows.Add( ResultsRow );
                            }
                        } else {
                            System.Console.WriteLine("Warning: Zero length line.  Skipping!");
                        }
                    }


                    ResultsTable.WriteXmlSchema("ResultsTable.xsd");
                    ResultsTable.WriteXml("ResultsTable.xml");

                    Results = true;
                }                
            }

            return(Results);
        }
    }
}
