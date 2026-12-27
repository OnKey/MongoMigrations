using System.Runtime.CompilerServices;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace MongoMigrations.Test
{
    internal static class GuidSerializerSetup
    {
        /// <summary>
        /// The driver has no default GUID format and the library leaves the choice to the application, so the tests
        /// have to register one before anything is serialised.
        /// </summary>
        [ModuleInitializer]
        internal static void Register() =>
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
    }
}
