using Microsoft.AspNetCore.Mvc.RazorPages;
using Индигра.Models;

namespace Индигра.Pages
{
    public class MaterialModel : PageModel
    {
        public MaterialInfo Material { get; set; }

        public void OnGet(string material)
        {
            if (!string.IsNullOrEmpty(material))
            {
                MaterialsData.Materials.TryGetValue(material, out var materialInfo);
                Material = materialInfo;
            }
        }
    }
}
