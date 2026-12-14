using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigmentefcore2.models
{
    internal class organizerprofile
    {
        public int OrganizerProfileId { get; set; }

        public string Bio { get; set; }

        public string Website { get; set; }

        public string Logo { get; set; }
        public int organizerid { set; get; }
         public organizer organizer { set; get; }
    }
}
