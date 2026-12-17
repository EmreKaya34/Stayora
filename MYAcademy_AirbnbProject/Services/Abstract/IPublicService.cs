using MYAcademy_AirbnbProject.Dtos.PublicDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IPublicService
    {
        Task<PublicHomeDto> GetHomeAsync();
        Task<List<PublicStayDto>> GetPublishedStaysAsync();
        Task<PublicListingDto> GetListingAsync();
        Task<PublicStayDetailDto?> GetStayDetailAsync(string id);
        Task<Dictionary<string, string>> CreateBookingRequestAsync(string houseId, PublicBookingRequestDto dto);
    }
}
