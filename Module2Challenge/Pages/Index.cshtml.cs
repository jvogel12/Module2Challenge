using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Module2Challenge.Pages;

public class IndexModel : PageModel
{
    [BindProperty]
    public int MilesDriven { get; set; }

    [BindProperty]
    public int GallonsUsed { get; set; }

    public double MilesPerGallon { get; set; }
    public bool ShowResult { get; set; }

    public void OnGet()
    {
        ShowResult = false;
    }

    public void OnPost()
    {
        if (GallonsUsed == 0)
        {
            ShowResult = false;
            return;
        }

        MilesPerGallon = (double)MilesDriven / GallonsUsed; //final calculation
        ShowResult = true;
    }
}