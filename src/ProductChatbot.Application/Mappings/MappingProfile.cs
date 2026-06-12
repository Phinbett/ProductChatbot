using AutoMapper;
using ProductChatbot.Application.DTOs;
using ProductChatbot.Domain.Entities;

namespace ProductChatbot.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.Similarity, o => o.Ignore())
            .ForMember(d => d.ScorePercentage, o => o.Ignore());
    }
}
