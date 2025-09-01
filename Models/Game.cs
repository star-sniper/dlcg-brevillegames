using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace BrevilleGames.Models
{
    public class Game
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(60)]
        public string? Genre { get; set; }

        [Range(1970, 2100)]
        public int ReleaseYear { get; set; }

        [Range(0, 1000)]
        [Precision(10,2)]
        public decimal Price { get; set; }

        public bool InStock { get; set; } = true;
    }
}
