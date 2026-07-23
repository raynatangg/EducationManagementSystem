using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TimetableUI : MonoBehaviour
{
    public GameObject timetableGrid;      // Parent object for the timetable grid
    public GameObject slotPrefab;         // Prefab for a single timetable slot
    public TMP_Dropdown universityDropdown; // Dropdown to select universities

    private Dictionary<string, Dictionary<string, GameObject>> timetableSlots = new Dictionary<string, Dictionary<string, GameObject>>();

    // Days will be represented as rows
    private string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" };

    // Times will be represented as columns
    private string[] times = { "8:00 AM", "10:00 AM", "12:00 PM", "2:00 PM" };

    void Start()
    {
        GenerateTimetableGrid();
    }

    // Generate the timetable grid with days as rows and times as columns
    private void GenerateTimetableGrid()
    {
        for (int i = 0; i <= days.Length; i++) // Including 0 for top-left empty corner
        {
            for (int j = 0; j <= times.Length; j++) // Including 0 for first column
            {
                GameObject slot = Instantiate(slotPrefab, timetableGrid.transform);

                // The first row and column are for labels (days and times)
                if (i == 0 && j == 0)
                {
                    slot.GetComponentInChildren<TMP_Text>().text = ""; // Top-left corner empty
                }
                else if (i == 0)
                {
                    // Time headers (first row)
                    slot.GetComponentInChildren<TMP_Text>().text = times[j - 1];
                }
                else if (j == 0)
                {
                    // Day headers (first column)
                    slot.GetComponentInChildren<TMP_Text>().text = days[i - 1];
                }
                else
                {
                    // Regular timetable slots
                    slot.GetComponentInChildren<TMP_Text>().text = ""; // Leave it empty initially

                    string day = days[i - 1];
                    string time = times[j - 1];

                    // Store slot for future access
                    if (!timetableSlots.ContainsKey(day))
                    {
                        timetableSlots[day] = new Dictionary<string, GameObject>();
                    }

                    timetableSlots[day][time] = slot;
                }
            }
        }
    }

    // Function to update the slot (based on course or teacher availability)
    public void UpdateSlot(string day, string time, string text)
    {
        if (timetableSlots.ContainsKey(day) && timetableSlots[day].ContainsKey(time))
        {
            timetableSlots[day][time].GetComponentInChildren<TMP_Text>().text = text;
        }
    }

    // Example method for updating the timetable
    public void AssignCourseToSlot(string day, string time, string courseName)
    {
        UpdateSlot(day, time, courseName);
    }

    // Reset timetable slots
    public void ResetTimetable()
    {
        foreach (var day in timetableSlots)
        {
            foreach (var time in day.Value)
            {
                time.Value.GetComponentInChildren<TMP_Text>().text = "";
            }
        }
    }
}
