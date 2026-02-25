using System.ComponentModel.DataAnnotations;

namespace Индигра.Models
{
    public class PriceTable
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string TableName { get; set; } = "Прайс-лист";
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        
        public virtual ICollection<PriceTableRow> Rows { get; set; } = new List<PriceTableRow>();
        public virtual ICollection<PriceTableColumn> Columns { get; set; } = new List<PriceTableColumn>();
    }

    public class PriceTableRow
    {
        public int Id { get; set; }
        public int TableId { get; set; }
        public virtual PriceTable Table { get; set; } = null!;
        
        public int OrderIndex { get; set; }
        
        public virtual ICollection<PriceTableCell> Cells { get; set; } = new List<PriceTableCell>();
    }

    public class PriceTableColumn
    {
        public int Id { get; set; }
        public int TableId { get; set; }
        public virtual PriceTable Table { get; set; } = null!;
        
        [Required]
        [StringLength(200)]
        public string Header { get; set; } = "";
        
        public int OrderIndex { get; set; }
        public string ColumnType { get; set; } = "text"; // text, number, currency
        public int Width { get; set; } = 150;
        
        public virtual ICollection<PriceTableCell> Cells { get; set; } = new List<PriceTableCell>();
    }

    public class PriceTableCell
    {
        public int Id { get; set; }
        public int RowId { get; set; }
        public virtual PriceTableRow Row { get; set; } = null!;
        
        public int ColumnId { get; set; }
        public virtual PriceTableColumn Column { get; set; } = null!;
        
        public string Value { get; set; } = "";
        public string Style { get; set; } = ""; // CSS стили для ячейки
    }
}
