using System;

namespace MongoMigrations.Collections;

public class MissingDbCollectionConfigurationException(string type)
    : Exception($"{type} does not have a mapping to a collection name configured")
{
}