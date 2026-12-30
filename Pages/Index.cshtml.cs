
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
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

        [BindProperty]
        public string EquipmentId { get; set; } = "";

        [BindProperty]
        public string EquipmentName { get; set; } = "";

        [BindProperty]
        public string InspectorName { get; set; } = "";

        [BindProperty]
        public DateTime InspectionDate { get; set; } = DateTime.Today;

        [BindProperty]
        public string Status { get; set; } = "Good";

        [BindProperty]
        public string Priority { get; set; } = "Medium";

        [BindProperty]
        public string Observation { get; set; } = "";

        // Boolean inspection parameters
        [BindProperty]
        public bool LeakageDetected { get; set; }

        [BindProperty]
        public bool AbnormalNoise { get; set; }

        [BindProperty]
        public bool OverheatingDetected { get; set; }

        [BindProperty]
        public bool CorrosionDetected { get; set; }

        [TempData]
        public string? Message { get; set; }

        // Dashboard summary counts
        public int TotalCount => InspectionRecords.Count;

        public int GoodCount =>
            InspectionRecords.Count(x => x.Status == "Good");

        public int MaintenanceCount =>
            InspectionRecords.Count(x => x.Status == "Needs Maintenance");

        public int HighPriorityCount =>
            InspectionRecords.Count(x => x.Priority == "High");

        public void OnGet()
        {
        }

        // Handles inspection form submission.
        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(EquipmentId) ||
                string.IsNullOrWhiteSpace(EquipmentName) ||
                string.IsNullOrWhiteSpace(InspectorName))
            {
                Message = "Please fill in all required fields.";
                return Page();
            }

            // Creates and stores a new inspection record.
            InspectionRecords.Add(new InspectionRecord
            {
                EquipmentId = EquipmentId,
                EquipmentName = EquipmentName,
                InspectorName = InspectorName,
                InspectionDate = InspectionDate,
                Status = Status,
                Priority = Priority,
                Observation = Observation,

                LeakageDetected = LeakageDetected,
                AbnormalNoise = AbnormalNoise,
                OverheatingDetected = OverheatingDetected,
                CorrosionDetected = CorrosionDetected
            });

            Message = "Inspection submitted successfully!";

            return RedirectToPage();
        }
    }

    // Represents one equipment inspection.
    public class InspectionRecord
    {
        public string EquipmentId { get; set; } = "";

        public string EquipmentName { get; set; } = "";

        public string InspectorName { get; set; } = "";

        public DateTime InspectionDate { get; set; }

        public string Status { get; set; } = "";

        public string Priority { get; set; } = "";

        public string Observation { get; set; } = "";

        // Boolean properties: true or false.
        public bool LeakageDetected { get; set; }

        public bool AbnormalNoise { get; set; }

        public bool OverheatingDetected { get; set; }

        public bool CorrosionDetected { get; set; }
    }
}
