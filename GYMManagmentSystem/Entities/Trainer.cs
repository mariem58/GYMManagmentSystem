using GYMManagmentSystem.Entities.Enum;

namespace GYMManagmentSystem.Entities
{
    public class Trainer:GymUser 
    {
       
        public DateTime HiringDate { get; set; }
        public Specialties Specialties { get; set; }
        public ICollection<Session> Sessions { get; set; } = default!;


    }
}
