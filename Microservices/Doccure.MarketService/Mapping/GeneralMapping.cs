using AutoMapper;
using Doccure.MarketService.Dtos.ProductDtos;
using Doccure.MarketService.Entities;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Update.Internal;
using StackExchange.Redis.Profiling;

namespace Doccure.MarketService.Mapping
{
    public class GeneralMapping : Profile 
    {
        public GeneralMapping()
        {
            CreateMap<Product, ResultProductDto>().ReverseMap();
            CreateMap<Product, GetByIdProductDto>().ReverseMap();
            CreateMap<Product, CreateProductDto>().ReverseMap();
            CreateMap<Product, UpdateProductDto>().ReverseMap();
        }
    }
}
