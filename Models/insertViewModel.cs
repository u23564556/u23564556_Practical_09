using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace u23564556_Practical_09.Models
{
    public class insertViewModel
    {
        public string Name { get; set; }

        [Display(Name = "Select Club")]
        public int SelectedClubID { get; set; }

        public int Age { get; set; }

        public decimal MFees { get; set; }

        public List<SelectListItem> Clubs { get; set; }
    }


}