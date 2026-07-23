using System;
using System.Collections.Generic;
using System.Linq;
using FishNet.Object;
using TMPro;
using UnityEngine;

public class TimetablesManager : NetworkBehaviour
{
    public static TimetablesManager instance;

    [SerializeField] private Transform timetableContainer;
    [SerializeField] private GameObject timetablePrefab;
    [SerializeField] public GameObject timetablePanel;
    [SerializeField] private GameObject timetableUniPrefab;
    [SerializeField] private GameObject timetableSelectionPanel;
    [SerializeField] private Transform timetableUniSpawnArea;
    [SerializeField] private ButtonsToggle buttonsToggle;
    [SerializeField] private TMP_Text uniName;
    [SerializeField] private TMP_Text idText;
    [SerializeField] private TMP_Text titlenameText;

    private readonly string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri" };
    private readonly string[] timeSlots = { "10 AM", "11 AM", "12 PM", "1 PM", "2 PM", "3 PM", "4 PM", "5 PM", "6 PM" };
    private string[,] timetableGrid = new string[5, 9]; // 5 days, 9 time slots

    [SerializeField] private float timetableChangeInterval = 150f; // 5 minutes in seconds
    private Dictionary<string, float> lastTimetableUpdateTimes = new Dictionary<string, float>();
    private HashSet<string> spawnedUniversities = new HashSet<string>();

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError($"{gameObject.name} : Another instance exists");
            return;
        }
        instance = this;
    }

    #region Timetable Management

    [ServerRpc(RequireOwnership = false)]
    public void LoadUniversitiesForCurrentTeacher(string userId)
    {
        string teacherId = ServerClientLogin.instance.GetCurrentTeacherId();
        DisplayPanelsAndTextTeacher(userId);

        List<Users> teachers = SaveManager.instance.LoadTeacherData();
        Users currentTeacher = teachers.FirstOrDefault(t => t.id == userId);

        if (currentTeacher != null)
        {
            foreach (var university in currentTeacher.universities)
            {
                SpawnUniversityObject(university);
            }
        }
    }

    [ObserversRpc]
    private void SpawnUniversityObject(Universities university)
    {
        if (spawnedUniversities.Contains(university.universityName)) return;

        GameObject universityObject = Instantiate(timetableUniPrefab, timetableUniSpawnArea);
        TMP_Text universityText = universityObject.transform.Find("Frontplate/AnimatedContent/Text").GetComponent<TMP_Text>();
        universityText.text = university.universityName;
        spawnedUniversities.Add(university.universityName);
    }

    public void GetSelectedUniversitiesForTeacher(string userId)
    {
        var selectedUniversities = GetSelectedUniversities();
        GenerateTimetableForTeacher(userId, selectedUniversities);
        ClearTimetableContainer();
    }

    public List<Universities> GetSelectedUniversities()
    {
        return buttonsToggle.selectedIndices
            .Where(index => index >= 0 && index < buttonsToggle.Toggles.Count)
            .Select(index => {
                GameObject universityObject = buttonsToggle.Toggles[index].gameObject;
                TMP_Text universityText = universityObject.transform.Find("Frontplate/AnimatedContent/Text")?.GetComponent<TMP_Text>();
                uniName.text = universityText.text;

                return new Universities { universityName = universityText.text };
            }).ToList();
    }

    [ServerRpc(RequireOwnership = false)]
    public void GenerateTimetableForTeacher(string userId, List<Universities> selectedUniversities)
    {
        //ClearTimetableContainer();
        //DisplayPanelsAndText(userId);
        var universities = SaveManager.instance.LoadUniversityData();
        Users user = SaveManager.instance.LoadTeacherData().FirstOrDefault(t => t.id == userId);
        if (user == null) return;

        timetableGrid = new string[5, 9];

        foreach (var course in user.courses)
        {
            foreach (var university in selectedUniversities)
            {
                var universityCourses = universities
                    .Where(u => u.universityName == university.universityName)
                    .SelectMany(u => u.courses)
                    .FirstOrDefault(c => c.subjectName == course.subjectName);

                if (universityCourses != null)
                {
                    PlaceCourseInTimetable(course, universityCourses);
                }
            }
        }

        SaveManager.instance.SaveTimetableData(userId, selectedUniversities.Select(u => u.universityName).ToList(), timetableGrid, days);
        UpdateTimetableStatus(userId);
        DisplayTimetable(CreateTimetableSlots(timetableGrid, days));
    }

    private void PlaceCourseInTimetable(Courses course, Courses universityCourses)
    {
        int period = universityCourses.period;

        for (int attempt = 0; attempt < 10; attempt++)
        {
            int dayIndex = UnityEngine.Random.Range(0, days.Length);
            int timeIndex = UnityEngine.Random.Range(0, timeSlots.Length - period + 1);

            if (CanPlaceCourse(dayIndex, timeIndex, period))
            {
                for (int j = 0; j < period; j++)
                {
                    timetableGrid[dayIndex, timeIndex + j] = course.subjectName;
                }
                Debug.Log($"Placed course: {course.subjectName} at Day: {days[dayIndex]}, Time: {timeSlots[timeIndex]} to {timeSlots[timeIndex + period - 1]}");
                break;
            }
        }
    }

    private bool CanPlaceCourse(int dayIndex, int timeIndex, int period)
    {
        for (int j = 0; j < period; j++)
        {
            if (!string.IsNullOrEmpty(timetableGrid[dayIndex, timeIndex + j]))
            {
                return false;
            }
        }
        return true;
    }

    private void ClearTimetableContainer()
    {
        foreach (Transform child in timetableContainer)
        {
            Destroy(child.gameObject);
        }
    }

    private void UpdateTimetableStatus(string userId)
    {
        lastTimetableUpdateTimes[userId] = Time.time;
    }

    [ObserversRpc]
    private void DisplayPanelsAndTextTeacher(string userId)
    {
        idText.text = $"Your ID: {userId}";
        timetableSelectionPanel.SetActive(true);
    }

    [ObserversRpc]
    public void DisplayPanelsAndTextStudent(string userId, string universityName)
    {
        idText.text = $"Your ID: {userId}";
        titlenameText.text = universityName;
        timetablePanel.SetActive(true);
        timetablePanel.transform.Find("University Btn").gameObject.SetActive(false);
    }

    private List<TimetableSlot> CreateTimetableSlots(string[,] timetableGrid, string[] days)
    {
        var timetableSlots = new List<TimetableSlot>();

        for (int day = 0; day < days.Length; day++)
        {
            var timeSlotsForDay = Enumerable.Range(0, timeSlots.Length)
                .Select(time => timetableGrid[day, time] ?? "")
                .ToList();

            timetableSlots.Add(new TimetableSlot(days[day], timeSlotsForDay));
        }

        return timetableSlots;
    }

    [ObserversRpc]
    private void DisplayTimetable(List<TimetableSlot> timetableSlots)
    {
        ClearTimetableContainer();

        if (!UsersManager.instance.isTeacher) 
        {
            timetablePanel.transform.Find("CancelBtn").gameObject.SetActive(false);
        }


        foreach (var slot in timetableSlots)
        {
            foreach (var courseName in slot.timeSlots)
            {
                GameObject timeSlotUI = Instantiate(timetablePrefab, timetableContainer);
                TMP_Text courseText = timeSlotUI.GetComponentInChildren<TMP_Text>();
                courseText.text = courseName;
                Debug.Log($"Created time slot for {courseName}");
            }
        }
    }
    
    public void GenerateStudentFunction(string userId)
    {
        timetablePanel.gameObject.SetActive(true);
        GenerateStudentTimetable(userId);
        Debug.Log("Came here");
    }

    [ObserversRpc]
    public void GenerateStudentFunctionObservevr(string userId)
    {
        GenerateStudentTimetable(userId);
        Debug.Log("Came here");
    }

    [ServerRpc(RequireOwnership = false)]
    public void GenerateStudentTimetable(string userId)
    {
        ClearTimetableContainer();
        Debug.Log("Generating timetable for student: " + userId);

        var universities = SaveManager.instance.LoadUniversityData();
        var student = SaveManager.instance.LoadStudentData().FirstOrDefault(s => s.id == userId);

        if (student == null)
        {
            Debug.LogError($"Student with ID {userId} not found.");
            return;
        }

        var studentUniversity = student.universities.FirstOrDefault();  
        if (studentUniversity == null)
        {
            Debug.LogError($"Student with ID {userId} is not associated with any university.");
            return;
        }

        var universityCourses = universities
            .Where(u => u.universityName == studentUniversity.universityName)
            .SelectMany(u => u.courses)
            .ToList();

        timetableGrid = new string[5, 9];
        HashSet<string> assignedCourses = new HashSet<string>();
        foreach (var course in student.courses)
        {
            var universityCourse = universityCourses.FirstOrDefault(c => c.subjectName == course.subjectName);
            if (universityCourse != null)
            {
                AssignCourseToStudentTimetable(course, universityCourse, studentUniversity.universityName, assignedCourses);
            }
        }

        SaveManager.instance.SaveTimetableData(userId, new List<string> { studentUniversity.universityName }, timetableGrid, days);
        UpdateTimetableStatus(userId);
        DisplayTimetable(CreateTimetableSlots(timetableGrid, days));
    }


    private void AssignCourseToStudentTimetable(Courses course, Courses universityCourses, string universityName, HashSet<string> assignedCourses)
    {
        var teachers = SaveManager.instance.LoadTeacherData()
            .Where(t => t.courses.Any(c => c.subjectName == course.subjectName))
            .ToList();

        foreach (var teacher in teachers)
        {
            var teacherTimetable = SaveManager.instance.LoadTimetableData(teacher.id, universityName);
            if (teacherTimetable == null) continue;

            foreach (var slot in teacherTimetable.timetableSlots)
            {
                int dayIndex = Array.IndexOf(days, slot.day);
                if (dayIndex < 0) continue;

                for (int j = 0; j < slot.timeSlots.Count; j++)
                {
                    if (slot.timeSlots[j] == course.subjectName && !assignedCourses.Contains(course.subjectName))
                    {
                        if (CanAssignCourseToStudent(dayIndex, j, universityCourses.period))
                        {
                            AssignCourseToGrid(course.subjectName, dayIndex, j, universityCourses.period);
                            assignedCourses.Add(course.subjectName);
                            Debug.Log($"Assigned {course.subjectName} to {slot.day} at {timeSlots[j]}");
                        }
                    }
                }
            }
        }
    }

    private bool CanAssignCourseToStudent(int dayIndex, int timeIndex, int period)
    {
        for (int j = 0; j < period; j++)
        {
            if (!string.IsNullOrEmpty(timetableGrid[dayIndex, timeIndex + j]))
            {
                return false;
            }
        }
        return true;
    }

    private void AssignCourseToGrid(string courseName, int dayIndex, int timeIndex, int period)
    {
        for (int j = 0; j < period; j++)
        {
            timetableGrid[dayIndex, timeIndex + j] = courseName;
        }
    }

    #endregion
}
