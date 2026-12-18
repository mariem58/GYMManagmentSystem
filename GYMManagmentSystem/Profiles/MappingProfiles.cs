
using AutoMapper;
using GYMManagmentSystem.Entities;
using GYMManagmentSystem.ViewModels.MemberViewModels;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace GYMManagmentSystem.Profiles
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            MapMember();


        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>();


            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} -{src.Address.City}"))
                .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.Membersubscriptions.Select(ms => ms.Plan.Name).FirstOrDefault()))
                .ForMember(dest => dest.MembershipStartDate, options => options.MapFrom(src => src.Membersubscriptions.Any() ? src.Membersubscriptions.First().StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipEndDate, options => options.MapFrom(src => src.Membersubscriptions.Any() ? src.Membersubscriptions.First().EndDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipStatus, options => options.MapFrom(src => src.Membersubscriptions.Any() ? src.Membersubscriptions.First().status : null));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address()
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City,
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.Street));

            CreateMap<UpdateMemberViewModel, Member>()
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                });
        }
    }
}
