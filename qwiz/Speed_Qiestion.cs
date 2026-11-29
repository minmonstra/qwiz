using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qwiz
{
    abstract class Speed_Qiestion:Qiestion
    {
        string qiestion { get;  }
        string answer1 { get; }
        string answer2 { get; }
        string answer3 { get; }
        bool isright { get; }
        int time { get; }
    }
}
