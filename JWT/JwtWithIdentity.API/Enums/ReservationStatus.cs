using System.ComponentModel.DataAnnotations;

namespace JwtWithIdentity.API.Enums
{
    public enum ReservationStatus
    {
        [Display(Name = "Onay Bekliyor")]
        Pending = 0,

        [Display(Name = "Onaylandı")]
        Approved = 1,

        [Display(Name = "İptal Edildi")]
        Cancelled = 2
    }
}
