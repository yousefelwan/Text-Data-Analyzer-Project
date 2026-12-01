using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Data_Analyzer_Project
{
    internal class FileAnlyzer
    {

        private AnalyzizResult result;
        public AnalyzizResult GetResult()
        {
            return result;
        }

        public void SetResult(AnalyzizResult result) { 
        
        this.result = result;
        
        }


    }
}
