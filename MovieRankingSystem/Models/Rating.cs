using System.ComponentModel.DataAnnotations;
namespace MovieRankingSystem.Models
{
    public class Rating
    {
        [Key]
        public int Id { get; set; }
        public int MovieId { get; set; }
        public int UserId { get; set; }
        public int Value { get; set; }
        public virtual Movie Movie { get; set; }
    }
}


