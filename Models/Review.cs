using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ASPCoreFirstApp.Models
{
    [BsonIgnoreExtraElements]
    public class Review
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public int MovieId { get; set; }              // lien vers le film (SQL Server)

     

        [BsonIgnoreIfNull]
        public int? Rating { get; set; }              // note

        [BsonIgnoreIfNull]
        public string? Comment { get; set; }          // commentaire

        [BsonIgnoreIfNull]
        public List<string>? Tags { get; set; }       // étiquettes

        [BsonIgnoreIfNull]
        public bool? Spoiler { get; set; }            // parfois

        [BsonIgnoreIfNull]
        public string? Language { get; set; }         // parfois

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonIgnore]
        public string? TagsText { get; set; }         // utilisé seulement par le formulaire
    }
}