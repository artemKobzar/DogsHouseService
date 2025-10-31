using System.Text.Json.Serialization;

namespace DogsHouseService.Model.DTOs
{
    public class DogAddDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("color")]
        public string Color { get; set; }


        [JsonPropertyName("tail_length")]
        public int TailLength { get; set; }

        [JsonPropertyName("weight")]
        public int Weight { get; set; }
    }
}
