using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rethi_Dobrescu_Alexandru_Lab7.Models
{
    public class ShopList
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        [MaxLength(250), Unique]
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
    }
}
