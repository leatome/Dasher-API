namespace DasherAPI.DTO
{
    public class CompanyUpdateDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Number { get; set; }
        public string Email { get; set; }
        public DateTimeOffset? Birthday { get; set; }
        public IFormFile Photo { get; set; }
        public string Description { get; set; }
    }
}
