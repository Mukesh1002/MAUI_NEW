using Maui.FreakyControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JumpList_ScrollBar.JumpList.ViewModels
{
    public class EnglishAlphabetProvider : IAlphabetProvider
    {
        private readonly string alphabets = "ABCDEFGHIJKLMNOPQRSTUVWXYZ#";

        public IEnumerable<char> GetAlphabet()
        {
            foreach (var c in alphabets)
            {
                yield return c;
            }
        }

        public int GetCount()
        {
            return alphabets.Length;
        }
    }
}
