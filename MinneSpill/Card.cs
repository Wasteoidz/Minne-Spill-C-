using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinneSpill
{
    internal class Card
    {
        public bool IsFlipped { get; set; }
        public int CardId { get; set; }
        public Image FrontImage { get; set; }
        public Image BackImage { get; set; }
    }
}
