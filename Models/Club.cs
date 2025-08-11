using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace u23564556_Practical_09.Models
{
	public class Club
	{
		[Display(Name = "Club ID")]
        public int ClubID { get; set; }

        [Display(Name = "Club Name")]
		public string ClubName { get; set; }
    }
}