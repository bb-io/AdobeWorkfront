using Newtonsoft.Json;

namespace Apps.AdobeWorkfront.Models.Dtos;

public record FilterDto
{
    [JsonProperty("fieldName")]
    public string FieldName { get; set; } = string.Empty;

    [JsonProperty("fieldValue", NullValueHandling = NullValueHandling.Ignore)]
    public string FieldValue { get; set; } = string.Empty;
    
    [JsonProperty("comparison")]
    public string Comparison { get; set; } = string.Empty;
}