using Renteffy.Domain.DTOs.UserTrans.Request;

namespace Renteffy.Domain.DTOs.Owner.Request
{
    public class AddPostRequestDto
    {
        public int UserId { get; set; }
        public int CategoryId { get; set; }
        public int PgTypeId { get; set; }
        public string PgName { get; set; } = default!;
        public string? ApartmentName { get; set; }
        public string HouseNo { get; set; } = default!;
        public string Street { get; set; } = default!;
        public string AreaName { get; set; } = default!;
        public string City { get; set; } = default!;
        public string State { get; set; } = default!;
        public string Pincode { get; set; } = default!;
        public string Mobile { get; set; } = default!;
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public int TotalFloors { get; set; }
        public int TotalRooms { get; set; }
        public int? CheckInTimeId { get; set; }
        public int? CheckOutTimeId { get; set; }
        public List<RoomPricingDto> RoomPricing { get; set; }
        public List<RoomStayingPeriodPricingDto> RoomStayingPeriodPricing { get; set; } = new();
        public List<PgBedRequestDto> Beds { get; set; } = new();
        public List<AmenitiesDto> Amenities { get; set; }
        public List<StayingPeriodsPostDto> StayingPeriods { get; set; }
        public List<FoodPostDto> FoodPosts { get; set; }
        public List<VibeDto> Vibes { get; set; }
        public List<MediaMetaDto> mediaMetas { get; set; }

    }
}
