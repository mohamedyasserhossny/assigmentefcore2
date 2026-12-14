using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigmentefcore2.models
{
    [Table("eventorgnizers")]
    internal class organizer
    {
        [Key]
        public int OrganizerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(150)]
        public string? CompanyName { get; set; }

        public bool IsVerified { get; set; }
        public organizerprofile organizerprofile { set; get; }

        public ICollection<Event> events { set; get; }
    }
}
