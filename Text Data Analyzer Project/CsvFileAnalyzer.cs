using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Data_Analyzer_Project
{
    internal class CsvFileAnalyzer : FileAnlyzer, IFileAnalyziz
    {
        public void FileAnlyziz(FileInfo info)
        {
            string[] FileString = File.ReadAllLines(info.FullName, Encoding.UTF8);

            AnalyzizResult res = new AnalyzizResult();
            var rowelement = FileString[0].Split(',');
            res.NumberOfFeilds = rowelement.Length;
            SetResult(res);
        }
    }
}
