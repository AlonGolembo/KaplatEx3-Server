using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using KaplatEx3_Server;

namespace KaplatEx3_Server.Data
{
    public class MongoBookContext
    {
        public IMongoCollection<Book> Books { get; }

        public MongoBookContext(string connectionString)
        {
            RegisterClassMap();

            var client = new MongoClient(connectionString);
            var database = client.GetDatabase("books");
            Books = database.GetCollection<Book>("books");
        }

        private static void RegisterClassMap()
        {
            if (BsonClassMap.IsClassMapRegistered(typeof(Book))) return;

            BsonSerializer.RegisterSerializer(typeof(Genre), new EnumSerializer<Genre>(BsonType.String));

            BsonClassMap.RegisterClassMap<Book>(cm =>
            {
                // rawid is the logical key in both DBs; Mongo's own "_id" (ObjectId) is left
                // unmapped so the driver ignores it on read and the server auto-assigns it on insert.
                cm.MapMember(b => b.id).SetElementName("rawid");
                cm.MapMember(b => b.title).SetElementName("title");
                cm.MapMember(b => b.author).SetElementName("author");
                cm.MapMember(b => b.year).SetElementName("year");
                cm.MapMember(b => b.price).SetElementName("price");
                cm.MapMember(b => b.genres).SetElementName("genres");
                cm.SetIgnoreExtraElements(true);
            });
        }
    }
}
