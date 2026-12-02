namespace JwtWithIdentity.API.DTOs.AboutDtos
{
    public class UpdateAboutDto
    {
        public int Id { get; set; }
        public string Subtitle { get; set; }
        public string Title { get; set; }
        public string StoryTitle { get; set; }
        public string StoryDescription { get; set; }
        public string StorySubDescription { get; set; }
        public string ImageUrl { get; set; }
        public string VisionTitle { get; set; }
        public string VisionDescription { get; set; }
        public string VisionItem1 { get; set; }
        public string VisionItem2 { get; set; }
        public string VisionItem3 { get; set; }
    }
}
