using System.Collections.Generic;
using System.Linq;

namespace Topic8.Models
{
    // ViewModel for Student Index page, supports searching and filtering
    public class StudentIndexViewModel
    {
        // Nested class: Store campus name and corresponding student count
        public class CampusWithCount
        {
            public string CampusName { get; set; } // Name of the campus
            public int StudentCount { get; set; } // Number of students in the campus

            // Computed property: Display "CampusName (StudentCount)"
            public string CampusNameWithCount
            {
                get
                {
                    return $"{CampusName} ({StudentCount})";
                }
            }
        }

        public IEnumerable<Student> Students { get; set; } // Filtered student list
        public string Search { get; set; } // Search keyword (from input)
        public string SelectedCampus { get; set; } // Selected campus for filtering
        public IEnumerable<CampusWithCount> CampusesWithCount { get; set; } // Campus list with student count
    }
}