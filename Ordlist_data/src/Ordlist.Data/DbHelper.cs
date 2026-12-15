namespace Ordlist.Data;

public sealed class DbHelper
{
    public string ConnectionString { get; }

    public DbHelper(string connectionString = "Data Source=ordlist.db")
    {
        ConnectionString = connectionString;
    }
}
