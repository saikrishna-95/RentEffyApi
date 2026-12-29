using Renteffy.Api.JsonConverters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Renteffy.Domain.DTOs.UserTrans.Response
{
    public class CheckOutTimeResponseDto
    {
        [Key]
        public int CheckOutTimeID { get; set; }
        [JsonConverter(typeof(TimeSpanAmPmConverter))]
        public TimeSpan CheckOutTime { get; set; } = TimeSpan.Zero;
        public int IsActive { get; set; }
    }
}
