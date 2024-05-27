using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DasherAPI.Modele
{
    public class Token
    {
        //uuid
        //petit service pour verifier si un token existe et  sil est valide

        [Key]

        public int Id_Token { get; set; }
        public required string token { get; set; }
        public DateTimeOffset? Expiration_Date { get; set; }
        public bool Is_Used { get; set; }

        [ForeignKey("UserId_User")]
        public int UserId_User { get; set; }
        public User User { get; set; }
    }
}
