using AutoMapper;
using ReactPharmacyPortal.Models;
using ReactPharmacyPortal.DTOs;
using ReactPharmacyPortal.Enums;

namespace ReactPharmacyPortal.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // User mappings
            CreateMap<User, UserDTO>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
            CreateMap<UserDTO, User>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => Enum.Parse<UserRole>(src.Role)))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => Enum.Parse<UserStatus>(src.Status)));
            CreateMap<RegisterUserDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            // Address mappings
            CreateMap<Address, AddressDTO>().ReverseMap();
            CreateMap<CreateAddressDto, Address>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());
            CreateMap<UpdateAddressDto, Address>()
                .ForMember(dest => dest.AddressId, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            // MedicineCategory mappings
            CreateMap<MedicineCategory, MedicineCategoryDTO>().ReverseMap();
            CreateMap<CreateMedicineCategoryDto, MedicineCategory>();
            CreateMap<UpdateMedicineCategoryDto, MedicineCategory>()
                .ForMember(dest => dest.CategoryId, opt => opt.Ignore());

            // Medicine mappings
            CreateMap<Medicine, MedicineDto>().ReverseMap();
            CreateMap<CreateMedicineDto, Medicine>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());
            CreateMap<UpdateMedicineDto, Medicine>()
                .ForMember(dest => dest.MedicineId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore());

            // Order mappings
            CreateMap<Order, OrderDto>().ReverseMap();
            CreateMap<CreateOrderDto, Order>()
                .ForMember(dest => dest.TotalAmount, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            // OrderItem mappings
            CreateMap<OrderItem, OrderItemDTO>().ReverseMap();
            CreateMap<CreateOrderItemDto, OrderItem>()
                .ForMember(dest => dest.Price, opt => opt.Ignore());
            CreateMap<UpdateOrderItemDto, OrderItem>()
                .ForMember(dest => dest.OrderItemId, opt => opt.Ignore())
                .ForMember(dest => dest.OrderId, opt => opt.Ignore())
                .ForMember(dest => dest.MedicineId, opt => opt.Ignore())
                .ForMember(dest => dest.Price, opt => opt.Ignore());

            // Prescription mappings
            CreateMap<Prescription, PrescriptionDto>().ReverseMap();
            CreateMap<CreatePrescriptionDto, Prescription>()
                .ForMember(dest => dest.UploadedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore());

            // Notification mappings
            CreateMap<Notification, NotificationDTO>().ReverseMap();
            CreateMap<CreateNotificationDto, Notification>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsRead, opt => opt.Ignore());
        }
    }
}
