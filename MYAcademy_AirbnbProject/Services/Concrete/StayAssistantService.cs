using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Dtos.AiDtos;
using MYAcademy_AirbnbProject.Dtos.PublicDtos;
using MYAcademy_AirbnbProject.Helpers;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class StayAssistantService : IStayAssistantService
    {
        private const int MaxCandidates = 8;
        private const int MaxSuggestions = 3;

        private readonly IPublicService _publicService;
        private readonly IAiService _aiService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public StayAssistantService(IPublicService publicService, IAiService aiService, IStringLocalizer<SharedResource> localizer)
        {
            _publicService = publicService;
            _aiService = aiService;
            _localizer = localizer;
        }

        public async Task<AiResult<StayAssistantResponseDto>> SuggestAsync(string message, CancellationToken cancellationToken = default)
        {
            var listing = await _publicService.GetListingAsync();
            var language = LanguageName(ContentLocalization.Language);
            var today = DateTime.UtcNow.Date;

            var criteriaInstruction =
                "You turn a guest's request for a place to stay in Milan into search filters. " +
                $"Today is {today:yyyy-MM-dd}. Available districts: {string.Join(", ", listing.DistrictNames)}. " +
                $"Available property types: {string.Join(", ", listing.CategoryNames)}. Available amenities: {string.Join(", ", listing.AmenityNames)}. " +
                "Return only JSON: {\"districts\": [string], \"categories\": [string], \"amenities\": [string], \"maxPrice\": number|null, \"guests\": int|null, \"minBedrooms\": int|null, \"checkIn\": \"yyyy-MM-dd\"|null, \"checkOut\": \"yyyy-MM-dd\"|null}. " +
                "Use only names from the lists above, written exactly as given. maxPrice is the nightly budget in euros. " +
                "Resolve relative dates such as 'next weekend' from today's date. Leave a field null or empty when the guest did not mention it.";

            var criteriaResult = await _aiService.GenerateJsonAsync<StayAssistantCriteriaDto>(criteriaInstruction, message, cancellationToken);
            if (!criteriaResult.Success || criteriaResult.Data == null)
                return AiResult<StayAssistantResponseDto>.Fail(criteriaResult.Error ?? AiErrors.BadResponse);

            var c = criteriaResult.Data;
            var checkIn = ParseDate(c.CheckIn);
            var checkOut = ParseDate(c.CheckOut);
            if (checkIn == null || checkOut == null || checkOut <= checkIn || checkIn < today) { checkIn = null; checkOut = null; }

            var candidates = listing.Stays
                .Where(s => c.Guests == null || s.GuestCapacity >= c.Guests)
                .Where(s => c.MaxPrice == null || s.PricePerNight <= c.MaxPrice)
                .Where(s => c.MinBedrooms == null || s.BedroomCount >= c.MinBedrooms)
                .Where(s => c.Districts.Count == 0 || c.Districts.Contains(s.DistrictName, StringComparer.OrdinalIgnoreCase))
                .Where(s => checkIn == null || IsAvailable(s.HouseId, checkIn.Value, checkOut!.Value, listing.BookedRanges))
                .Select(s => new
                {
                    Stay = s,
                    Score = s.AmenityNames.Count(a => c.Amenities.Contains(a, StringComparer.OrdinalIgnoreCase)) * 2
                            + (c.Categories.Contains(s.CategoryName, StringComparer.OrdinalIgnoreCase) ? 3 : 0)
                            + s.Rating / 5.0
                })
                .OrderByDescending(x => x.Score)
                .ThenByDescending(x => x.Stay.Rating)
                .Take(MaxCandidates)
                .Select(x => x.Stay)
                .ToList();

            var response = new StayAssistantResponseDto { Criteria = DescribeCriteria(c, checkIn, checkOut) };
            if (candidates.Count == 0)
            {
                response.Reply = _localizer["Bu kriterlere uygun müsait bir konaklama bulamadım. Bütçeyi, tarihleri ya da semti esneterek tekrar deneyebilirsiniz."];
                return AiResult<StayAssistantResponseDto>.Ok(response);
            }

            var candidateJson = JsonSerializer.Serialize(candidates.Select(s => new
            {
                id = s.HouseId, title = s.Title, district = s.DistrictName, type = s.CategoryName, pricePerNight = s.PricePerNight,
                guests = s.GuestCapacity, bedrooms = s.BedroomCount, rating = Math.Round(s.Rating, 1), reviews = s.ReviewCount, amenities = s.AmenityNames
            }));
            var pickInstruction =
                $"You are Stayora's friendly stay assistant. Reply in {language}. " +
                $"From the candidate homes (JSON) choose the best {MaxSuggestions} for the guest's request and explain each choice in one short sentence. " +
                "Return only JSON: {\"reply\": string (one or two friendly sentences), \"picks\": [{\"id\": string, \"reason\": string}]}. " +
                "Only use ids from the candidates and only mention facts that appear in the candidate data.";
            var pickResult = await _aiService.GenerateJsonAsync<StayAssistantPickDto>(pickInstruction, $"Guest request: {message}\nCandidates: {candidateJson}", cancellationToken);

            var byId = candidates.ToDictionary(x => x.HouseId);
            var picks = pickResult.Success && pickResult.Data != null
                ? pickResult.Data.Picks.Where(p => byId.ContainsKey(p.Id)).DistinctBy(p => p.Id).Take(MaxSuggestions).ToList()
                : new List<StayAssistantPickItemDto>();
            if (picks.Count == 0)
                picks = candidates.Take(MaxSuggestions).Select(s => new StayAssistantPickItemDto { Id = s.HouseId }).ToList();

            response.Reply = pickResult.Success && !string.IsNullOrWhiteSpace(pickResult.Data?.Reply)
                ? pickResult.Data!.Reply
                : _localizer["İsteğinize en uygun konaklamalar bunlar."];
            response.Suggestions = picks.Select(p => ToSuggestion(byId[p.Id], p.Reason, checkIn, checkOut, c.Guests)).ToList();
            return AiResult<StayAssistantResponseDto>.Ok(response);
        }

        private static bool IsAvailable(string houseId, DateTime checkIn, DateTime checkOut, List<PublicBookedRangeDto> booked) =>
            !booked.Any(b => b.HouseId == houseId && b.CheckInDate.Date < checkOut && b.CheckOutDate.Date > checkIn);

        private static DateTime? ParseDate(string? value) =>
            DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d.Date : null;

        private List<string> DescribeCriteria(StayAssistantCriteriaDto c, DateTime? checkIn, DateTime? checkOut)
        {
            var list = new List<string>();
            list.AddRange(c.Districts);
            list.AddRange(c.Categories);
            if (c.Guests != null) list.Add(_localizer["{0} misafir", c.Guests.Value]);
            if (c.MaxPrice != null) list.Add(_localizer["En fazla {0} € / gece", c.MaxPrice.Value.ToString("0", CultureInfo.CurrentCulture)]);
            if (c.MinBedrooms != null) list.Add(_localizer["En az {0} yatak odası", c.MinBedrooms.Value]);
            if (checkIn != null) list.Add($"{checkIn.Value.ToString("d MMM", CultureInfo.CurrentCulture)} – {checkOut!.Value.ToString("d MMM", CultureInfo.CurrentCulture)}");
            list.AddRange(c.Amenities);
            return list;
        }

        private static StayAssistantSuggestionDto ToSuggestion(PublicStayDto s, string reason, DateTime? checkIn, DateTime? checkOut, int? guests)
        {
            var query = new List<string>();
            if (checkIn != null) { query.Add($"checkin={checkIn:yyyy-MM-dd}"); query.Add($"checkout={checkOut:yyyy-MM-dd}"); }
            if (guests != null) query.Add($"guests={guests}");
            return new StayAssistantSuggestionDto
            {
                HouseId = s.HouseId, Title = s.Title, DistrictName = s.DistrictName, CategoryName = s.CategoryName,
                PricePerNight = s.PricePerNight, Rating = s.Rating, ReviewCount = s.ReviewCount, GuestCapacity = s.GuestCapacity,
                ImageUrl = s.Images.FirstOrDefault(), Reason = reason ?? "",
                Url = $"/konaklama/{s.HouseId}" + (query.Count > 0 ? "?" + string.Join("&", query) : "")
            };
        }

        private static string LanguageName(string code) => code switch
        {
            "en" => "English",
            "it" => "Italian",
            _ => "Turkish"
        };
    }
}
