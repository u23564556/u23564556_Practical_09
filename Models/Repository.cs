using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using Tutorial14.Controllers;

namespace u23564556_Practical_09.Models
{
	public class Repository
	{
       public static List<Club> GetClub()
        {
            var clubs = new List<Club>();
            clubs.Add(new Club { ClubID = 1, ClubName = "Blue Sky" });
            clubs.Add(new Club { ClubID = 2, ClubName = "Rotary" });
            clubs.Add(new Club { ClubID = 3, ClubName = "Red Hat" });
            clubs.Add(new Club { ClubID = 4, ClubName = "Spicy" });
            return clubs;
        }

        

    

}
}