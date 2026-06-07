using UnityEngine;
using SQLite4Unity3d;

[Table("Places")]
public class Place
{
    [PrimaryKey, AutoIncrement]
    public int id { get; set; }
    public string name { get; set; }
    public string category { get; set; }
    public string full_desc { get; set; }
    public string model_name { get; set; }
    public string image_name { get; set; }
    public string map_url { get; set; }
    public int is_favorite { get; set; }
}