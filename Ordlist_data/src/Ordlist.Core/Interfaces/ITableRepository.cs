using Ordlist.Core.Entities;

namespace Ordlist.Core.Interfaces;

public interface ITableRepository
{
    IReadOnlyList<Table> GetAll();
    Table? GetById(int id);
    void Update(Table table);
}
