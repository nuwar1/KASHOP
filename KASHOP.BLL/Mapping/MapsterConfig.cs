using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KASHOP.DAL.Dto;
using KASHOP.DAL.Models;
using Mapster;

namespace KASHOP.BLL.Mapping
{
    public static class MapsterConfig
    {
        public static void MapsterConfigRegister()
        {
            TypeAdapterConfig<Category, CategoryResponse>.NewConfig()
            .Map(dest => dest.Name, src => src.CategoryTranslations.Where(t => t.Language == CultureInfo.CurrentUICulture.Name)
            .Select(t => t.Name).FirstOrDefault());

            TypeAdapterConfig<Product, ProductResponse>.NewConfig()
            .Map(dest => dest.Name, src => src.ProductTranslations.Where(t => t.Language == CultureInfo.CurrentUICulture.Name)
            .Select(t => t.Name).FirstOrDefault())
            .Map(dest => dest.Description, src => src.ProductTranslations.Where(t => t.Language == CultureInfo.CurrentUICulture.Name)
            .Select(t => t.Description).FirstOrDefault());

            TypeAdapterConfig<CartItem, CartItemResponse>.NewConfig()
            .Map(dest => dest.ProductName, src => src.Product.ProductTranslations.Where(t => t.Language == CultureInfo.CurrentUICulture.Name)
            .Select(t => t.Name).FirstOrDefault())
            .Map(dest=>dest.Price, src=>src.Product.Price)
            .Map(dest => dest.MainImage, src => src.Product.MainImage);
        }
    }
}
