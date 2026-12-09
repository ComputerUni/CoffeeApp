namespace JwtWithIdentity.API.DTOs.SubscriberDtos
{
    public class ResultSubscriberDto
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public bool IsSpecialOffer { get; set; }
        public DateTime SubscribedDate { get; set; }
    }
}
