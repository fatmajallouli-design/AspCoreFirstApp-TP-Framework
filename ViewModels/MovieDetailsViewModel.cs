using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.ViewModels
{
    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; } = null!;           // SQL Server
        public List<Review> Reviews { get; set; } = new();  // MongoDB
        public double? AverageRating { get; set; }          // MongoDB
        public Review NewReview { get; set; } = new();      // formulaire « Donner un avis »
    }
}