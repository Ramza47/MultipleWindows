using System;
using System.Collections.Generic;
using System.Text;

namespace multipleWindows
{
    internal class Questions
    {
        public string questiontxt { get; set; }
        public List<Answers> Karabo { get; set; }

        // Constructor to initialize the question text and the list of answers
        public Questions(string quesTxt, List<Answers> ans)
        {
            questiontxt = quesTxt;
            Karabo = ans;
        }
    }
}
