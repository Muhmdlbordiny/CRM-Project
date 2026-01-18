using AutoMapper;
using CRM.Application.DTOs.Auth;
using CRM.Application.DTOs.Customers;
using CRM.Application.DTOs.Leads;
using CRM.Application.DTOs.Opportunities;
using CRM.Application.DTOs.Tickets;
using CRM.Domain.Entities;

namespace CRM.Application.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // Auth
        CreateMap<User, UserDto>();

        // Customers
        CreateMap<Customer, CustomerDto>();
        CreateMap<CreateCustomerDto, Customer>();
        CreateMap<UpdateCustomerDto, Customer>();

        // Leads
        CreateMap<Lead, LeadDto>()
            .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.Name : null))
            .ForMember(dest => dest.AssignedToUserName, opt => opt.MapFrom(src => src.AssignedToUser != null ? src.AssignedToUser.UserName : null));
        CreateMap<CreateLeadDto, Lead>();
        CreateMap<UpdateLeadDto, Lead>();

        // Opportunities
        CreateMap<Opportunity, OpportunityDto>()
            .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer.Name))
            .ForMember(dest => dest.AssignedToUserName, opt => opt.MapFrom(src => src.AssignedToUser != null ? src.AssignedToUser.UserName : null));
        CreateMap<CreateOpportunityDto, Opportunity>();

        // Tickets
        CreateMap<Ticket, TicketDto>()
            .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer.Name))
            .ForMember(dest => dest.AssignedToUserName, opt => opt.MapFrom(src => src.AssignedToUser != null ? src.AssignedToUser.UserName : null));
        CreateMap<CreateTicketDto, Ticket>();
    }
}
