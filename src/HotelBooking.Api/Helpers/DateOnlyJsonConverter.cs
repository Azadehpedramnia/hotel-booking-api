using System.Text.Json;
using System.Text.Json.Serialization;

namespace HotelBooking.Api.Helpers
{
    /// <summary>
    /// Custom JSON converter for serializing and deserializing <see cref="DateOnly"/> values using the "yyyy-MM-dd" format.
    /// </summary>
    public class DateOnlyJsonConverter : JsonConverter<DateOnly>
    {
        /// <summary>
        /// The date format used for serialization and deserialization.
        /// </summary>
        private const string Format = "yyyy-MM-dd";

        /// <summary>
        /// Reads and converts a JSON string to a <see cref="DateOnly"/> using the defined format.
        /// </summary>
        /// <param name="reader">The JSON reader.</param>
        /// <param name="typeToConvert">The type to convert to.</param>
        /// <param name="options">Serialization options.</param>
        /// <returns>The parsed <see cref="DateOnly"/> value.</returns>
        public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => DateOnly.ParseExact(reader.GetString()!, Format);


        /// <summary>
        /// Writes a <see cref="DateOnly"/> value to the JSON output using the defined format.
        /// </summary>
        /// <param name="writer">The JSON writer.</param>
        /// <param name="value">The <see cref="DateOnly"/> value to write.</param>
        /// <param name="options">Serialization options.</param>
        public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
            => writer.WriteStringValue(value.ToString(Format));
    }
}
