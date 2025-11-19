namespace maui_crud_app.Models
{
    public class DiegoFlores23020026
    {
        [SQLite.PrimaryKey, SQLite.AutoIncrement]
        public int Id { get; set; }

        [SQLite.MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [SQLite.MaxLength(100)]
        public string? Email { get; set; }

        [SQLite.MaxLength(20)]
        public string? Phone { get; set; }
    }
}
