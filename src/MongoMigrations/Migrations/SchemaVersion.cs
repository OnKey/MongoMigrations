using System;
using MongoDB.Bson;

namespace MongoMigrations.Migrations
{
    /// <summary>
    /// Represents the current version of the DB schema
    /// </summary>
    internal record SchemaVersion(int Version)
    {
        private static readonly Guid DefaultId = Guid.Parse("5D6D0977-EB1E-4D15-84F4-6535A411F306");

        /// <summary>
        /// Required for mongo. This is a BsonValue rather than a Guid so that it doesn't depend on which GUID
        /// representation the application has registered, and so an ID read from an existing database is written back
        /// unchanged. New databases use CSharpLegacy, which is what version 1.x wrote by default.
        /// </summary>
        public BsonValue Id = new BsonBinaryData(DefaultId, GuidRepresentation.CSharpLegacy);
    }
}