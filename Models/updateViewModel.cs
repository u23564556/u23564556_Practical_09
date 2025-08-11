using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace u23564556_Practical_09.Models
{
    public class UpdateViewModel
    {
        [Display(Name = "Member ID")]
        public int MemberID { get; set; }

        [Display(Name = "Member Name")]
        public string Name { get; set; }

        [Display(Name = "Select Club")]
        public int SelectedClubID { get; set; }
        public List<SelectListItem> Clubs { get; set; }

        [Display(Name = "Age")]
        public int Age { get; set; }

        [Display(Name = "Membership Fee")]
        public decimal MFees { get; set; }
    }
}