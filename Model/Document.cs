using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Documents_Kanashevich.Model
{
    public class Document
    {
        int id {  get; set; } 
        string src { get; set; }
        string name { get; set; }
        string user { get; set; }
        int id_document { get; set; }
        DateTime date { get; set; }
        int status { get; set; }
        string vector { get; set; }

    }
}
