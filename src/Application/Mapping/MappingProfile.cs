using AutoMapper;
using Domain.Entities;
using Application.DTOs.Products;
using Application.DTOs.Items;
using Application.DTOs.Auth;

namespace Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Product mappings
        CreateMap<Product, ProductResponse>();
        CreateMap<CreateProductRequest, Product>();
        CreateMap<UpdateProductRequest, Product>();

        // Item mappings
        CreateMap<Item, ItemResponse>();
        CreateMap<CreateItemRequest, Item>();
        CreateMap<UpdateItemRequest, Item>();

        // User mappings
        CreateMap<User, AuthResponse>()
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()))
            .ForMember(dest => dest.AccessToken, opt => opt.Ignore())
            .ForMember(dest => dest.RefreshToken, opt => opt.Ignore());
    }
}
