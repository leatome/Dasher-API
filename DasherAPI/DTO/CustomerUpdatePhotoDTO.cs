namespace DasherAPI.DTO
{
    public class CustomerUpdatePhotoDTO
    {
        public int id_User { get; set; }
        public IFormFile Photo { get; set; }
    }
}
