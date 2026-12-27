using System;
using MongoDB.Bson.IO;
using MongoDB.Bson.IO.Generator;

namespace MongoMigrations.MigrationRunner;

internal class BsonWriteIntercept(IBsonWriter inner) : BsonWriterAdapter(inner)
{
    private Action<IBsonWriter>? actionBeforeEnd;
    private int depth = 0;

    internal void BeforeEndDocument(Action<IBsonWriter> action) => this.actionBeforeEnd = action;

    public override void WriteStartDocument()
    {
        this.depth++;
        base.WriteStartDocument();
    }
    
    public override void WriteEndDocument()
    {
        this.depth--;
        
        // only run if we're ending the top level doc, not nested documents
        if (IsTopLevelDocument())
        {
            this.actionBeforeEnd?.Invoke(this.inner);
        }
        
        base.WriteEndDocument();
    }

    private bool IsTopLevelDocument()
    {
        return this.depth == 0;
    }
}