using GYMManagmentSystem.Entities.Enum;
using System.ComponentModel.DataAnnotations;

namespace GYMManagmentSystem.ViewModels.MemberViewModels
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage = "Name is Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name Must be between 2 and 50")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name Must be Letters or Spaces only")]
        public string Name { get; set; } = default!;
        [Required(ErrorMessage = "Email is Required")]
        [StringLength(100, ErrorMessage = "Email at max is 100 chars")]
        [EmailAddress(ErrorMessage = "Email Must be format x@gmail.com")]
        public string Email { get; set; } = default!;
        [Required(ErrorMessage = "Phone is Required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$")]
        public string Phone { get; set; } = default!;
        [Required(ErrorMessage = "DateOfBirth is Required")]
        [DataType (DataType.Date)]
        [Display(Name ="Date Of Birth")]
        public DateOnly DateOfBirth { get; set; }
        [Required(ErrorMessage = "Gender is Required")]
        [EnumDataType(typeof(Gender))]
        public Gender Gender { get; set; }
        [Required(ErrorMessage = "Building Number is Required")]
        [Range(1,9000,ErrorMessage ="Building Number Must be between 1 to 9000")]
        [Display(Name ="Building No.")]
        public int BuildingNumber { get; set; }
        [Required(ErrorMessage = "City is Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "City Must be between 2 and 50")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City Must be Letters or Spaces only")]

        public string City { get; set; }
        [Required(ErrorMessage = "Street is Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Street Must be between 2 and 50")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street Must be Letters or Spaces only")]

        public string Street { get; set; }

    }
}
