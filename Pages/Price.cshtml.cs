using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Индигра.Data;

namespace Индигра.Pages
{
    public class PriceModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        
        public PriceModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public string TableTitle { get; set; } = "Прайс-лист";
        public TableViewModel? TableData { get; set; }

        public async Task OnGetAsync()
        {

            try
            {
                var table = await _context.PriceTables
                    .Include(t => t.Columns.OrderBy(c => c.OrderIndex))
                    .Include(t => t.Rows.OrderBy(r => r.OrderIndex))
                        .ThenInclude(r => r.Cells)
                    .FirstOrDefaultAsync();

                if (table != null)
                {
                    TableTitle = table.TableName;
                    TableData = new TableViewModel
                    {
                        Columns = table.Columns.Select(c => new ColumnViewModel
                        {
                            Header = c.Header,
                            ColumnType = c.ColumnType,
                            Width = c.Width
                        }).ToList(),
                        Rows = table.Rows.Select(r => new RowViewModel
                        {
                            Cells = r.Cells
                                .OrderBy(cell => cell.Column.OrderIndex)
                                .Select(cell => new CellViewModel
                                {
                                    Value = cell.Value,
                                    Style = cell.Style
                                }).ToList()
                        }).ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                // В случае ошибки базы данных, показываем пустую таблицу
                TableData = new TableViewModel
                {
                    Columns = new List<ColumnViewModel>(),
                    Rows = new List<RowViewModel>()
                };
            }
        }
    }

    public class TableViewModel
    {
        public List<ColumnViewModel> Columns { get; set; } = new();
        public List<RowViewModel> Rows { get; set; } = new();
    }

    public class ColumnViewModel
    {
        public string Header { get; set; } = "";
        public string ColumnType { get; set; } = "";
        public int Width { get; set; }
    }

    public class RowViewModel
    {
        public List<CellViewModel> Cells { get; set; } = new();
    }

    public class CellViewModel
    {
        public string Value { get; set; } = "";
        public string Style { get; set; } = "";
    }
}
