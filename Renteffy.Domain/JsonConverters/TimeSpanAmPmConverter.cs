using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Renteffy.Api.JsonConverters
{
    public class TimeSpanAmPmConverter : JsonConverter<TimeSpan>
    {
        public override TimeSpan Read(ref Utf8JsonReader reader,Type typeToConvert,JsonSerializerOptions options)
        {
            return DateTime.ParseExact(reader.GetString()!,"hh:mm tt",CultureInfo.InvariantCulture).TimeOfDay;
        }

        public override void Write(Utf8JsonWriter writer,TimeSpan value,JsonSerializerOptions options)
        {
            writer.WriteStringValue(DateTime.Today.Add(value).ToString("hh:mm tt", CultureInfo.InvariantCulture));
        }
    }
}
