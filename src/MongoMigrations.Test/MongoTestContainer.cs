using System;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Driver;

namespace MongoMigrations.Test
{
    /// <summary>
    /// Spins up a local MongoDB in a container for integration testing
    /// </summary>
    public class MongoTestContainer : IDisposable
    {
        private readonly IContainer container;
        public IMongoDatabase Db { get; }
        private const int MongoPort = 27017;

        public MongoTestContainer()
        {
            this.container = new ContainerBuilder("mongo:8.0")
                .WithPortBinding(MongoTestContainer.MongoPort, true) // random host port, so other instances don't clash
                .WithWaitStrategy(Wait.ForUnixContainer().UntilMessageIsLogged("Waiting for connections"))
                .Build();

            this.container.StartAsync().Wait();

            this.Db = this.GetDb();
        }
        public void Dispose()
        {
            this.container.DisposeAsync().AsTask().Wait();
        }

        private IMongoDatabase GetDb()
        {
            var settings = MongoClientSettings.FromConnectionString(
                $"mongodb://{this.container.Hostname}:{this.container.GetMappedPublicPort(MongoTestContainer.MongoPort)}");

            var client = new MongoClient(settings);
            var pack = new ConventionPack
            {
                new EnumRepresentationConvention(BsonType.String)
            };

            ConventionRegistry.Register("CustomConventions", pack, t => true);

            return client.GetDatabase("testDb");
        }
    }
}