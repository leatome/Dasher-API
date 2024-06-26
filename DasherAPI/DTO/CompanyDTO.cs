namespace DasherAPI.DTO
{
    public class CompanyDTO
    {
        public string Name { get; set; }
        public string Password { get; set; }
        public string Number { get; set; }
        public string Email { get; set; }
        public DateTimeOffset? Birthday { get; set; }
        public IFormFile Photo { get; set; }
        public string Description { get; set; }
        public IFormFile Kbis { get; set; }
    }
}
