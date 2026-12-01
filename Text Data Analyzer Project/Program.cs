using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Data_Analyzer_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome To File Analyzer");
            Console.WriteLine("Please enter path of folder to anlysis");

            string userinput=Console.ReadLine();

            

            DirectoryInfo info=new DirectoryInfo(userinput);

            if (!info.Exists) {

                Console.WriteLine("Floder is not found");
                return;
            
            }

            var filenames=info.GetFiles();
            IFileAnalyziz Fle;

            foreach (var item in filenames)
            {
                if (item.Extension == ".txt")
                {
                    Fle = new TextFileAnalyzer();
                    Fle.FileAnlyziz(item);
                    var res=((FileAnlyzer)Fle).GetResult();

                    Console.WriteLine($"File name : {item.Name}");
                    Console.WriteLine($"Word count : {res.NumberOfWords}");
                    Console.WriteLine($"Character count : {res.NumberOfCharacters}");
                    Console.WriteLine($"Line count : {res.NumberOfLines}");
                }
                else if(item.Extension == ".csv")
                {

                    Fle = new CsvFileAnalyzer();
                    Fle.FileAnlyziz(item);
                    var res = ((FileAnlyzer)Fle).GetResult();

                    Console.WriteLine($"File name : {item.Name}");
                    Console.WriteLine($"Filed count : {res.NumberOfFeilds}");
                  
                }
            }
        }
    }
}
