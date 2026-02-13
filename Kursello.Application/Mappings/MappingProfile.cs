using AutoMapper;
using Kursello.Application.DTOs;
using Kursello.Domain.Entities;

namespace Kursello.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<User, UserDto>();
            CreateMap<CreateUserDto, User>();
            CreateMap<CreateUserDto, Master>();
            CreateMap<UpdateUserDto, User>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<UpdateUserDto, Master>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Master mappings
            CreateMap<Master, MasterDto>()
                .IncludeBase<User, UserDto>();
            CreateMap<Master, UserDto>();

            // Order mappings
            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => $"{src.Customer.FirstName} {src.Customer.LastName}"))
                .ForMember(dest => dest.AcceptedMasterName, opt => opt.MapFrom(src => 
                    src.AcceptedMaster != null ? $"{src.AcceptedMaster.FirstName} {src.AcceptedMaster.LastName}" : null));

            CreateMap<CreateOrderDto, Order>();
            CreateMap<UpdateOrderDto, Order>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // OrderResponse mappings
            CreateMap<OrderResponse, OrderResponseDto>()
                .ForMember(dest => dest.MasterName, opt => opt.MapFrom(src => $"{src.Master.FirstName} {src.Master.LastName}"))
                .ForMember(dest => dest.MasterSpecialization, opt => opt.MapFrom(src => src.Master.Specialization))
                .ForMember(dest => dest.MasterAvatarUrl, opt => opt.MapFrom(src => src.Master.AvatarUrl));

            CreateMap<CreateOrderResponseDto, OrderResponse>();

            // Portfolio mappings
            CreateMap<MasterPortfolio, PortfolioItemDto>();
            CreateMap<CreatePortfolioItemDto, MasterPortfolio>();
            CreateMap<UpdatePortfolioItemDto, MasterPortfolio>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Message mappings
            CreateMap<Message, MessageDto>()
                .ForMember(dest => dest.SenderName, opt => opt.MapFrom(src => $"{src.Sender.FirstName} {src.Sender.LastName}"))
                .ForMember(dest => dest.SenderAvatarUrl, opt => opt.MapFrom(src => src.Sender.AvatarUrl))
                .ForMember(dest => dest.ReceiverName, opt => opt.MapFrom(src => $"{src.Receiver.FirstName} {src.Receiver.LastName}"));

            CreateMap<CreateMessageDto, Message>();

            // Auth mappings
            CreateMap<User, AuthResponseDto>();
            CreateMap<Master, AuthResponseDto>()
                .IncludeBase<User, AuthResponseDto>();
        }
    }
}