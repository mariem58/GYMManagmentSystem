
using AutoMapper;
using GYMManagmentSystem.Entities;
using GYMManagmentSystem.Repoditeris.Contract;
using GYMManagmentSystem.Services.Contract;
using GYMManagmentSystem.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace GYMManagmentSystem.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;

        public MemberService(IMemberRepository memberRepository, IMapper mapper,IMembershipRepository membershipRepository)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
        }



        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(
            CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);

            var memberViewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return memberViewModels;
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


            return _mapper.Map<Member, MemberDetailsViewModel>(member);
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));
            if (!isOldEnough)
                return false;
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email))
                return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone))
                return false;

            var member = _mapper.Map<Member>(model);
            var result = await _memberRepository.AddAsync(member, ct);
            return result > 0;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdate(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id);
            if (member is null)
                return null;

            return _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member= await _memberRepository.FirstOrDefaultAsync(m=>m.Id == id,true,ct);
            if (member is null)
                return false;
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id !=id))
                return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id !=id))
                return false;

             _mapper.Map(model,member);
            member.UpdatedAt= DateTime.UtcNow;

            var result = await _memberRepository.UpdateMemberAsync(ct);
            return result>0 ;
            
        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m=>m.Id==id,true,ct);

            if (member is null) return false;
            if(await _membershipRepository.AnyAsync(ms=>ms.MemberId==id && ms.EndDate>DateTime.UtcNow,ct))
                return false;
            var result=await _memberRepository.DeleteAsync(member,ct);
            return result > 0;

        }
    }
}
