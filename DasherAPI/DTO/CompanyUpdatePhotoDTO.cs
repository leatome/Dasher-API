namespace DasherAPI.DTO
{
    public class CompanyUpdatePhotoDTO
    {
        public int id_User { get; set; }
        public IFormFile Photo { get; set; }
    }
}
