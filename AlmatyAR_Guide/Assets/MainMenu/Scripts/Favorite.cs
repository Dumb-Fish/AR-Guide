using SQLite4Unity3d;

[Table("UserFavorites")] 
public class FavoriteRecord
{
    [PrimaryKey, AutoIncrement]
    public int id { get; set; }

    public int user_id { get; set; } 
    public int place_id { get; set; }
}