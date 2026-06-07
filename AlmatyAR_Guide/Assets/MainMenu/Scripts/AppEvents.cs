using UnityEngine;
using SQLite4Unity3d;

[Table("Events")]
public class AppEvent
{
    [PrimaryKey, AutoIncrement]
    public int id { get; set; }
    public string title { get; set; }
    public string date_str { get; set; }
    public string image_name { get; set; }
    public string full_text { get; set; }

    public int is_online { get; set; }
    public string image_url { get; set; }
}