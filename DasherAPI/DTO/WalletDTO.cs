using System.ComponentModel.DataAnnotations;

namespace DasherAPI.DTO
{
    public class WalletDTO
    {
        [Required]
        public string Name { get; set; }

        [Required]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "Votre RIB doit contenir 11 chiffres")]
        public string Rib { get; set; }

        [Required]
        [RegularExpression(@"^\d{16}$", ErrorMessage = "Votre numéro de carte doit contenir 16 chiffres")]
        public string Num_Wallet { get; set; }

        [Required]
        [DateGreaterThanToday(ErrorMessage = "La date d'expiration doit être supérieure à la date d'aujourd'hui !")]
        public DateTimeOffset Expiration_date { get; set; }

        [Required]
        [RegularExpression(@"^\d{3}$", ErrorMessage = "Le cryptogramme doit contenir 3 chiffres")]
        public int Cvc { get; set; }

        [Required]
        public int UserId_User { get; set; }

        public class DateGreaterThanTodayAttribute : ValidationAttribute
        {
            public override bool IsValid(object value)
            {
                if (value is DateTimeOffset date)
                {
                    return date > DateTimeOffset.Now;
                }
                return false;
            }
        }
    }
}
