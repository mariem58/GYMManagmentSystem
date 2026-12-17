using System.ComponentModel.DataAnnotations.Schema;

namespace GYMManagmentSystem.Entities
{
    public class Membership:BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public Member Member { get; set; } = default!;
        public int MemberId { get; set; }

        public Plan Plan { get; set; }=default!;
        public int PlanId { get; set; }

        [NotMapped]
        public string status => StartDate > DateTime.Now ? "Upcomming" : EndDate > DateTime.UtcNow ? "Active" : "Expired"; //computed property

    }
}
