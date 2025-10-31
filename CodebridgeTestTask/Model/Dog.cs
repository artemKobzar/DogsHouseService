using System.Text.Json.Serialization;

namespace DogsHouseService.Model
{
    public class Dog
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }

        [JsonPropertyName("tail_length")]
        public int TailLength { get; set; }
        public int Weight { get; set; }
    }
}
