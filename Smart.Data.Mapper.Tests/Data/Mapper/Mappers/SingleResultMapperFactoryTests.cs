namespace Smart.Data.Mapper.Mappers;

using Microsoft.Data.Sqlite;

public sealed class SingleResultMapperFactoryTests
{
    //--------------------------------------------------------------------------------
    // Query
    //--------------------------------------------------------------------------------

    [Fact]

    public void QueryList()
    {
        using var con = new SqliteConnection($"Data Source=file:{Guid.NewGuid():N}?mode=memory&cache=shared");
        con.Open();
        con.Execute("CREATE TABLE Data (Id int PRIMARY KEY, Name text)");
        con.Execute("INSERT INTO Data (Id, Name) VALUES (1, 'test1')");
        con.Execute("INSERT INTO Data (Id, Name) VALUES (2, 'test2')");

        var list = con.QueryList<int>("SELECT Id FROM Data ORDER BY Id").ToList();

        Assert.Equal(2, list.Count);
        Assert.Equal(1, list[0]);
        Assert.Equal(2, list[1]);

        var list2 = con.QueryList<string>("SELECT Name FROM Data ORDER BY Id").ToList();
        Assert.Equal(2, list.Count);
        Assert.Equal("test1", list2[0]);
        Assert.Equal("test2", list2[1]);
    }

    [Fact]
    public void QueryListThrowsWhenTextColumnHasInteger()
    {
        using var con = new SqliteConnection($"Data Source=file:{Guid.NewGuid():N}?mode=memory&cache=shared");
        con.Open();
        con.Execute("CREATE TABLE Data (Id int PRIMARY KEY, Name)");
        con.Execute("INSERT INTO Data (Id, Name) VALUES (1, 'test')");
        con.Execute("INSERT INTO Data (Id, Name) VALUES (2, 123)");

        Assert.Throws<InvalidCastException>(() => con.QueryList<string>("SELECT Name FROM Data ORDER BY Id"));
    }
}
