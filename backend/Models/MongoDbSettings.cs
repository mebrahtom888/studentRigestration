namespace StudentRegistrationSystem.Models
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = "mongodb://localhost:27018";
        public string DatabaseName { get; set; } = "StudentRegistrationDb";
        public string CollectionName { get; set; } = "Students";
    }
}
