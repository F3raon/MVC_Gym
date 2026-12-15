using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_Gym.Entities
{
    public class Membership : BaseEntity
    {
        public int MemberId { get; set; }
        public Member? Member { get; set; }
        public int PlanId { get; set; }
        public Plan? Plan { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        [NotMapped]
        public string Status
        {
            get
            {
                if (EndDate <= DateTime.Now)
                    return "Expired";
                if (StartDate > DateTime.Now)
                    return "Upcoming";
                return "Active";
            }
        }

        [NotMapped]
        public bool IsActive => EndDate > DateTime.Now;
    }
}
