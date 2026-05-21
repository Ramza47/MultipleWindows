using System;
using System.Collections.Generic;
using System.Text;

namespace multipleWindows
{
    internal class Answers
    {
        public string Text { get; set; }
        public bool IsCorrect { get; set; }

        public Answers(string text, bool isCoct)
        {
            Text = text;
            IsCorrect = isCoct;
        }
    }
}
