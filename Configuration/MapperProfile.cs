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
            CreateMap<Mail, MailViewModel>().ReverseMap();

            CreateMap<Mail, MailViewModel>();
            CreateMap<MailViewModel, Mail>();

            CreateMap<Mail, SendMailViewModel>();

        }
    }
}