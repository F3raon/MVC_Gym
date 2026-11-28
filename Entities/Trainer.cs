using MVC_Gym.Entities.Enums;

namespace MVC_Gym.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties Specialties { get; set; }
        public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();
    }
}
