
using GYMManagmentSystem.Repoditeris.Contract;
using GYMManagmentSystem.Services.Contract;
using GYMManagmentSystem.ViewModels.MemberViewModels;

namespace GYMManagmentSystem.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(
            CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);

            return members.Select(x => new MemberViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,
                Gender = x.Gender.ToString()
            });
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsWithPlan(
            int id,
            DateTime now,
            CancellationToken ct = default)
        {
            var member = await _memberRepository
                .GetMemberByIdWithCurrentOrUpcomingMembershipAsync(id, now, ct);

            if (member is null)
            {
                return null;
            }

            var membership = member.Membersubscriptions.FirstOrDefault();

            var memberDetailsToReturn = new MemberDetailsViewModel
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),

                Address = $"{member.Address.BuildingNumber} - {member.Address.Street}",

                PlanName = membership?.Plan?.Name,

                MembershipStartDate = membership?.StartDate.ToShortDateString(),

                MembershipEndDate = membership?.EndDate.ToShortDateString(),

                MembershipStatus = membership?.status.ToString()
            };

            return memberDetailsToReturn;
        }
    }
}
