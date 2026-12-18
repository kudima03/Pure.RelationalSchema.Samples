using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.HashCodes;
using Pure.RelationalSchema.Samples.Schemas;

namespace Pure.RelationalSchema.Samples.Tests.Schemas;

public sealed record ForeignKeyReferencedColumnsAreUniqueTests
{
    private static readonly IEnumerable<ISchema> Schemas =
    [
        new EmptyRelationalSchema(),
        new SingleTableRelationalSchema(),
        new RelationalSchemaWithoutForeignKeys(),
        new RelationalSchemaWithIndexes(),
        new RelationalSchemaWithAllColumnTypes(),
        new RelationalSchemaWithForeignKeys(),
        new RelationalSchemaWithCompositeForeignKey(),
        new RelationalSchemaWithSelfReferencingTable(),
        new AuditRelationalSchema(),
        new RefsRelationalSchema(),
        new FullRelationalSchema(),
    ];

    [Fact]
    public void ReferencedColumnsAreCoveredByUniqueIndex()
    {
        // EmptyColumnsForeignKey references no columns on purpose, so it needs no index.
        IEnumerable<IForeignKey> foreignKeys = Schemas
            .SelectMany(s => s.ForeignKeys)
            .Where(f => f.ReferencedColumns.Any());

        Assert.All(
            foreignKeys,
            f =>
                Assert.Contains(
                    f.ReferencedTable.Indexes,
                    i => i.IsUnique.BoolValue && HasSameColumns(i, f.ReferencedColumns)
                )
        );
    }

    private static bool HasSameColumns(IIndex index, IEnumerable<IColumn> columns)
    {
        return index.Columns.Count() == columns.Count()
            && columns.All(c =>
                index.Columns.Any(i => new ColumnHash(i).SequenceEqual(new ColumnHash(c)))
            );
    }
}
