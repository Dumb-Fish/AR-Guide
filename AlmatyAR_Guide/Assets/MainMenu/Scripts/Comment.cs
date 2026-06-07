using SQLite4Unity3d;

[Table("Comments")]
public class Comment
{
    [PrimaryKey, AutoIncrement]
    public int id { get; set; }

    public int place_id { get; set; }
    public int user_id { get; set; }
    public string user_name { get; set; }
    public string text { get; set; } 
}