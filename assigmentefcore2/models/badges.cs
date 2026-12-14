using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigmentefcore2.models
{
    internal class badges
    {
        public int BadgeId { get; set; }

        public string BadgeNumber { get; set; }

        public DateTime IssueDate { get; set; }

        public badgetier tier { get; set; }
        public int attendeid { set; get; }
        public attende attende { set; get; }
    }
}
