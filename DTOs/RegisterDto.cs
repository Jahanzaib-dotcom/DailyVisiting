namespace DailyVisitorAPI.DTOs
{
    public class RegisterDto
    {
        // USER
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string UserPassword { get; set; }
        public string Gender { get; set; }
        public string ContactNo { get; set; }
        public string Role { get; set; } // Resident / Provider

        // ADDRESS
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string Country { get; set; }
        public string Province { get; set; }
        public string City { get; set; }
        public string Area { get; set; }
        public string LocationType { get; set; }

        // PROVIDER ONLY
        public int? ServiceRadiusKm { get; set; }
    }
}