using SQLite;

namespace BumbTudorLab7.Models
{
    public class ShopList
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        [MaxLength(250), Unique]
        public string Description { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        // Sarcina 2: Am adăugat proprietatea Budget
        public decimal Budget { get; set; }
    }
}