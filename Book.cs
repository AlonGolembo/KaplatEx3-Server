using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KaplatEx3_Server
{
    public enum Genre
    {
        SCI_FI,
        NOVEL,
        HISTORY,
        MANGA,
        ROMANCE,
        PROFESSIONAL
    }
    public class Book
    {
        public int id { get; set; }
        public string title { get; set; }
        public string author { get; set; }
        public int year { get; set; }
        public int price { get; set; }
        public List<Genre> genres { get; set; }
    }
}
