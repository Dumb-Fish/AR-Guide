using SQLite4Unity3d;

[Table("Users")]
public class User
{
    [PrimaryKey, AutoIncrement]
    public int id { get; set; }

    public string name { get; set; }

    [Unique]
    public string email { get; set; }

    public string password_hash { get; set; }
}