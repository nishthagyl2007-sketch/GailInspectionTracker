
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;

namespace GailInspectionTracker.Pages
{
    public class IndexModel : PageModel
    {
        // Stores inspection records temporarily in memory.
        public static List<InspectionRecord> InspectionRecords { get; } = new();

        // Makes records available to the webpage.
        public List<InspectionRecord> Records => InspectionRecords;

        // Receives values entered in the form.
        [BindProperty]
        public string EquipmentId { get; set; } = "";

        [BindProperty]
        public string EquipmentName { get; set; } = "";

        [BindProperty]
        public string Status { get; set; } = "Good";

        [BindProperty]
        public string Observation { get; set; } = "";

        // Displays a message after submission.
        public string Message { get; set; } = "";

        // Summary counts.
        public int TotalCount => InspectionRecords.Count;

        public int GoodCount =>
            InspectionRecords.Count(x => x.Status == "Good");

        public int MaintenanceCount =>
            InspectionRecords.Count(x => x.Status == "Needs Maintenance");

        // Runs when the page is opened.
        public void OnGet()
        {
        }

        // Runs when the form is submitted.
        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(EquipmentId) ||
                string.IsNullOrWhiteSpace(EquipmentName))
            {
                Message = "Please enter the Equipment ID and Equipment Name.";
                return Page();
            }

            InspectionRecords.Add(new InspectionRecord
            {
                EquipmentId = EquipmentId,
                EquipmentName = EquipmentName,
                Status = Status,
                Observation = Observation
            });

            Message = "Inspection submitted successfully!";

            // Clear the form after successful submission.
            EquipmentId = "";
            EquipmentName = "";
            Status = "Good";
            Observation = "";

            ModelState.Clear();

            return RedirectToPage();
        }
    }

    // Represents one equipment inspection.
    public class InspectionRecord
    {
        public string EquipmentId { get; set; } = "";
        public string EquipmentName { get; set; } = "";
        public string Status { get; set; } = "";
        public string Observation { get; set; } = "";
    }
}
