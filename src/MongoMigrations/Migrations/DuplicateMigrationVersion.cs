using System;

namespace MongoMigrations.Migrations;

public class DuplicateMigrationVersion(Type t, int version)
    : Exception($"Multiple document migrations defined for type {t} with version number {version}")
{
}