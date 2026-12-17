using AutoMapper;
using MYAcademy_AirbnbProject.Dtos.AppUserDtos;
using MYAcademy_AirbnbProject.Dtos.CategoryDtos;
using MYAcademy_AirbnbProject.Dtos.DistrictDtos;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Dtos.AmenityDtos;
namespace MYAcademy_AirbnbProject.Mapping
{
    public class GeneralMapping:Profile
    {
        public GeneralMapping()
        {
            CreateMap<Category, CreateCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();
            CreateMap<Category, ResultCategoryDto>().ReverseMap();
            CreateMap<Category, GetByIdCategoryDto>().ReverseMap();
            CreateMap<Category, ResultCategoryWithStatsDto>();
            CreateMap<GetByIdCategoryDto, UpdateCategoryDto>();

            CreateMap<House, CreateHouseDto>().ReverseMap();
            CreateMap<House, UpdateHouseDto>().ReverseMap();
            CreateMap<House, ResultHouseDto>().ReverseMap();
            CreateMap<House, GetByIdHouseDto>().ReverseMap();
            CreateMap<GetByIdHouseDto, UpdateHouseDto>();

            CreateMap<District, CreateDistrictDto>().ReverseMap();
            CreateMap<District, UpdateDistrictDto>().ReverseMap();
            CreateMap<District, ResultDistrictDto>().ReverseMap();
            CreateMap<District, GetByIdDistrictDto>().ReverseMap();
            CreateMap<District, ResultDistrictWithStatsDto>();
            CreateMap<GetByIdDistrictDto, UpdateDistrictDto>();

            CreateMap<Amenity, CreateAmenityDto>().ReverseMap();
            CreateMap<Amenity, UpdateAmenityDto>().ReverseMap();
            CreateMap<Amenity, ResultAmenityDto>().ReverseMap();
            CreateMap<Amenity, GetByIdAmenityDto>().ReverseMap();
            CreateMap<Amenity, ResultAmenityWithUsageDto>();
            CreateMap<GetByIdAmenityDto, UpdateAmenityDto>();

            CreateMap<Review, CreateReviewDto>().ReverseMap();
            CreateMap<Review, UpdateReviewDto>().ReverseMap();
            CreateMap<Review, ResultReviewDto>().ReverseMap();
            CreateMap<Review, GetByIdReviewDto>().ReverseMap();

            CreateMap<AppUser, CreateAppUserDto>().ReverseMap();
            CreateMap<AppUser, UpdateAppUserDto>().ReverseMap();
            CreateMap<AppUser, ResultAppUserDto>().ReverseMap();
            CreateMap<AppUser, GetByIdAppUserDto>().ReverseMap();
            CreateMap<AppUser, ResultCustomerWithStatsDto>();
            CreateMap<GetByIdAppUserDto, UpdateAppUserDto>();

            CreateMap<Reservation, ResultReservationWithDetailsDto>();
            CreateMap<Reservation, GetByIdReservationDto>();
            CreateMap<GetByIdReservationDto, UpdateReservationDto>();

            CreateMap<Review, ResultReviewWithAppUserDto>().ForMember(x => x.FirstName, opt => opt.Ignore()).ForMember(x => x.LastName, opt => opt.Ignore());


        }
    }
}
