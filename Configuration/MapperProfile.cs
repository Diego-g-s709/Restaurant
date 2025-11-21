using AutoMapper;
using Restaurant.Models;
using Restaurant.ViewModels;
using Restaurant.ViewModels.MailViewModel;

namespace Restaurant.Configuration
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // --- MAILS ---
            CreateMap<Mail, MailViewModel>().ReverseMap();
            CreateMap<Mail, SendMailViewModel>();

            // --- GEBRUIKERS ---
            CreateMap<RegisterViewModel, CustomUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Actief, opt => opt.MapFrom(src => true));

            CreateMap<CreateEmployeeViewModel, CustomUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Actief, opt => opt.MapFrom(src => true));

            CreateMap<CustomUser, EditMedewerkerViewModel>()
                .ForMember(dest => dest.RolId, opt => opt.Ignore());

            CreateMap<EditMedewerkerViewModel, CustomUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email));
        }
    }
}
