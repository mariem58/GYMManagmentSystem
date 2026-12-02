using GYMManagmentSystem.Entities.Enum;

namespace GYMManagmentSystem.Entities
{
    public class Trainers:GymUser 
    {
       
        public DateTime HiringDate { get; set; }
        public Specialties Specialties { get; set; }


    }
}
