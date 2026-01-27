namespace ElevatorSystem.API.Models
{
    public class ApiKeySettings
    {
        public string HeaderName { get; set; } = "X-Api-Key"; // default
        public string Value { get; set; } = string.Empty;
    }
}
