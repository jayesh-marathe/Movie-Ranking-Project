namespace MovieRankingSystem.Models
{
    public class MovieFeatures
    {
        public int MovieId { get; set; }
        public uint GroupId { get; set; }
        public float Label { get; set; } 
        public float GenreMatch { get; set; }
        public float AvgRating { get; set; }
        public float Popularity { get; set; }
    }
}


