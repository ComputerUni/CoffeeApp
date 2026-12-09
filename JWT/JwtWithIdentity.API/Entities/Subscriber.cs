namespace JwtWithIdentity.API.Entities
{
    public class Subscriber
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public bool IsSpecialOffer { get; set; }
        public DateTime SubscribedDate { get; set; }
    }
}
