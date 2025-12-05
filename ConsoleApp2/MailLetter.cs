using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class MailLetter
    {
        public string? Sender;
        public string? Subject;
        public bool isImportant;

        public MailLetter(string s, string sb, bool isi) 
        {
            Sender = s;
            Subject = sb;
            isImportant = isi;
        }
    }
}
