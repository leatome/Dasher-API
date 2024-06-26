namespace DasherAPI.DTO
{
    public class CustomerUpdateDTO
    {
        public string Name { get; set; }
        public string Pseudo { get; set; }
        public string Number { get; set; }
        public string Email { get; set; }
        public DateTimeOffset? Birthday { get; set; }
        public IFormFile Photo { get; set; }
    }
}
