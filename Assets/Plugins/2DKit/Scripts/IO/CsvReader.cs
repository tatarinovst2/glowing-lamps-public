using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace Kit.IO
{
    public static class CsvReader
    {
        public static List<List<string>> ReadFile(string filepath, char lineSeparator = '\n', char columnSeparator = ',',
            bool skipEmptyLines = true, Encoding encoding = null)
        {
            if (encoding == null)
            {
                encoding = Encoding.UTF8;
            }
            
            return Read(File.ReadAllText(filepath, encoding: encoding), lineSeparator, columnSeparator, skipEmptyLines);
        }
        
        public static List<List<string>> ReadTextAsset(TextAsset textAsset, char lineSeparator = '\n', 
            char columnSeparator = ',', bool skipEmptyLines = true)
        {
            return Read(textAsset.text, lineSeparator, columnSeparator, skipEmptyLines);
        }
        
        public static List<List<string>> Read(string text, char lineSeparator = '\n', char columnSeparator = ',',
            bool skipEmptyLines = true)
        {
            List<List<string>> result = new List<List<string>>();
            
            string[] lines = SplitExcludeSeparator(text, lineSeparator);

            foreach (string line in lines)
            {
                if (skipEmptyLines && line.Trim(columnSeparator) == "")
                {
                    continue;
                }
                
                List<string> columns = new List<string>();
                
                string[] lineColumns = SplitExcludeSeparator(line, columnSeparator);
                
                // Remove quotes from the start and end of the columns
            
                for (int i = 0; i < lineColumns.Length; i++)
                {
                    string lineColumn = lineColumns[i].Trim();
                
                    if (lineColumn.Length > 1 && lineColumn[0] == '"' && lineColumn[^1] == '"')
                    {
                        lineColumns[i] = lineColumn.Substring(1, lineColumn.Length - 2);
                    }
                }
                
                //

                foreach (string column in lineColumns)
                {
                    columns.Add(column);
                }

                result.Add(columns);
            }

            return result;
        }

        private static string[] SplitExcludeSeparator(string text, char separator)
        {
            StringBuilder sb = new StringBuilder();
            List<string> result = new List<string>();
            bool insideQuote = false;

            foreach (char character in text)
            {
                if (character == '"')
                {
                    insideQuote = !insideQuote;
                }
                else if (character == separator && insideQuote == false)
                {
                    result.Add(sb.ToString());
                    sb.Length = 0;
                    continue;
                }

                sb.Append(character);
            }
            
            result.Add(sb.ToString());

            return result.ToArray();
        }
    }
}