using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EEnnn.IO.Parser {
    public class HTMLParser {

        // TODO: Finish....
        public static Boolean ParseTable(String Content, ref System.Data.DataTable ResultsTable) {
            Boolean Results = false;

            System.Text.RegularExpressions.Regex RegexTable = new System.Text.RegularExpressions.Regex(@"(<table [^>]*?>[\s\S]*?</table>)");
            System.Text.RegularExpressions.Regex RegexRow = new System.Text.RegularExpressions.Regex(@"(<tr>[\s\S]*?</tr>)");
            System.Text.RegularExpressions.Regex RegexColumn = new System.Text.RegularExpressions.Regex(@"<td[\s\S]*?>([\s\S]*?)</td>");
            System.Text.RegularExpressions.MatchCollection MatchCollectionTable;
            System.Text.RegularExpressions.MatchCollection MatchesRow;
            System.Text.RegularExpressions.MatchCollection MatchesColumn;


            if ((Content == null) || (Content.Length < 13)) {
                System.Console.WriteLine("Error: Please provide valid Content!");
            } else if ((MatchCollectionTable =  RegexTable.Matches(Content)).Count() != 1) {
                System.Console.WriteLine("Error: Please provide valid Content with exactly one table!");
            } else {
                foreach (System.Text.RegularExpressions.Match MatchTable in MatchCollectionTable) {
                    MatchesRow = RegexRow.Matches(MatchTable.Captures[0].Value);
                    System.Console.WriteLine(MatchesRow.Count);
                }
            }

            return (Results);
        }
    }
}
