using GYMManagmentSystem.Entities.Enum;

namespace GYMManagmentSystem.Entities
{
    public class Member:GymUser
    {
        
        public string? Photo { get; set; }

        public ICollection<Membership> Membersubscriptions { get; set; } = default!;
    }
}
