using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Data_Analyzer_Project
{
    internal class TextFileAnalyzer : FileAnlyzer, IFileAnalyziz
    {
        public void FileAnlyziz(FileInfo info)
        {
          string FileString=File.ReadAllText(info.FullName, Encoding.UTF8);

            AnalyzizResult res=new AnalyzizResult();

           
           var word=FileString.Split(new char[] { ' ','\n','r'});
            res.NumberOfWords =word.Length;
            res.NumberOfCharacters = FileString.Length;
            var Line= FileString.Split(new char[] {  '\n', 'r' });
            res.NumberOfLines = Line.Length;

            SetResult(res);
        }
    }
}
