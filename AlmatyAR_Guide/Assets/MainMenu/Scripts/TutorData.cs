using SQLite4Unity3d;
[Table("Tutors")]

public class TutorData
{
    [PrimaryKey, AutoIncrement]
    public int id { get; set; }
    public string title { get; set; }
    public string image_name { get; set; }
    public string full_text { get; set; }
}