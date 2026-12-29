using Renteffy.Api.JsonConverters;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Renteffy.Domain.DTOs.UserTrans.Response
{
    public class CheckInTimeResponseDto
    {
        [Key]
        public int CheckInTimeID { get; set; }
        [JsonConverter(typeof(TimeSpanAmPmConverter))]
        public TimeSpan CheckInTime { get; set; } = TimeSpan.Zero;
        public int IsActive { get; set; }
    }
}
