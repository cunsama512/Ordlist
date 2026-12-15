using Ordlist.Core.Entities;
using Ordlist.Core.Interfaces;

namespace Ordlist.Data.Repositories;

public class TableRepository : ITableRepository
{
    private readonly DbHelper _dbHelper;
    private readonly List<Table> _tables = [];

    public TableRepository(DbHelper dbHelper)
    {
        _dbHelper = dbHelper;
    }

    public IReadOnlyList<Table> GetAll() => _tables.AsReadOnly();

    public Table? GetById(int id) => _tables.FirstOrDefault(t => t.Id == id);

    public void Update(Table table)
    {
        var index = _tables.FindIndex(t => t.Id == table.Id);
        if (index >= 0)
        {
            _tables[index] = table;
        }
    }
}
