using EventPlannerWebApplication.Models;
using System;
using System.Collections.Generic;

namespace EventPlannerWebApplication.Data
{
    public class SampleData
    {
        public List<User> Users { get; set; }
        public List<Event> Events { get; set; }

        public SampleData()
        {
            Users = new List<User>
            {
                new User { Id = 1, FirstName = "Sadia Afrin", LastName = "Khan", ContactNumber = "01626019518", Email = "sadibabu@gmail.com", UserType = 1 },
                new User { Id = 2, FirstName = "Md.Tarikul Islam", LastName = "Bhuyen", ContactNumber = "01768268054", Email = "tarikul.bhuyen@hotmail.com", UserType = 2 },
                new User { Id = 3, FirstName = "Md.Reduan Islam", LastName = "Rafi", ContactNumber = "01627171861", Email = "reduanislam2564@gmail.com", UserType = 3 },
                new User { Id = 4, FirstName = "Sharmen Sultana", LastName = "Joty", ContactNumber = "01544552515", Email = "iamjotybau@gmail.com", UserType = 4 }
            };

            Events = new List<Event>
            {
                new Event { Id = 1, Name = "Tech Conference", Description = "Annual Technology Conference", Date = new DateTime(2025, 9, 10), Address = "Novo Theatre, Bijoy Sarani, Dhaka", AssignedUserId = 1 },
                new Event { Id = 2, Name = "Electronics Festival", Description = "25th National Electronics Festival", Date = new DateTime(2025, 8, 15), Address = "Walton Plaza, Kaliakoir, Gazipur", AssignedUserId = 3 },
                new Event { Id = 3, Name = "Business Workshop", Description = "Business Strategy Workshop", Date = new DateTime(2025, 9, 25), Address = "IBA Bhaban, University of Dhaka", AssignedUserId = 2 },
                new Event { Id = 4, Name = "Agri Fest", Description = "Annual Agricultural Event", Date = new DateTime(2025, 10, 5), Address = "Auditorium, Bangladesh Agricultural University, Mymensingh", AssignedUserId = 4 }
            };

            // Assign user objects to events
            foreach (var eventItem in Events)
            {
                eventItem.AssignedUser = Users.Find(u => u.Id == eventItem.AssignedUserId)!;
            }
        }
    }
}