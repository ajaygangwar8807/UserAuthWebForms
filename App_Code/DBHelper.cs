using MongoDB.Driver;
using MongoDB.Bson;
using System.Configuration;

public class DBHelper
{
    private static IMongoDatabase database;

    static DBHelper()
    {
        var client = new MongoClient(ConfigurationManager.AppSettings["MongoConnection"]);
        database = client.GetDatabase("UserDB");
    }

    public static IMongoCollection<BsonDocument> GetUserCollection()
    {
        return database.GetCollection<BsonDocument>("Users");
    }
}