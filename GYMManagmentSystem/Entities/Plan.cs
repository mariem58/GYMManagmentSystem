namespace GYMManagmentSystem.Entities
{
    public class Plan
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool isActive { get; set; }

    }
}
