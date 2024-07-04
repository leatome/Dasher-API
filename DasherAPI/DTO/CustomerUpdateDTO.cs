namespace DasherAPI.DTO
{
    public class CustomerUpdateDTO
    {
        public int id_User { get; set; }
        public string Name { get; set; }
        public string Pseudo { get; set; }
        public string Number { get; set; }
        public string Email { get; set; }
        public DateTimeOffset? Birthday { get; set; }
    }
}
