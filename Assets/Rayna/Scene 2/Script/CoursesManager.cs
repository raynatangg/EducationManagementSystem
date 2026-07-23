using FishNet.Object;
using FishNet.Object.Synchronizing;
using MixedReality.Toolkit.UX;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class CoursesManager : NetworkBehaviour
{
    public static CoursesManager instance;

    [Header("Courses")]
    [SerializeField] private GameObject coursePrefab;
    [SerializeField] private Transform courseSpawnArea;
    [SerializeField] private ButtonsToggle courseToggle;
    [SerializeField] private GameObject courseButtonSelectionTeacher;
    [SerializeField] private GameObject courseButtonSelectionStudent;

    [Header("Universities")]
    [SerializeField] private GameObject universityPrefab;
    [SerializeField] private Transform universitySpawnArea;
    [SerializeField] public ButtonsToggle universityToggle;

    [Header("Panels")]
    [SerializeField] GameObject courseSelectionPanel;
    [SerializeField] GameObject universitySelectionPanel;
    public GameObject TeacherPanel;
    [SerializeField] GameObject StudentPanel;

    private readonly SyncList<Courses> courses = new SyncList<Courses>();
    private readonly SyncList<Universities> universities = new SyncList<Universities>();

    #region Netwoking
    public override void OnStartServer()
    {
        base.OnStartServer();
        courses.OnChange += OnCoursesChanged;
        //universities.OnChange += OnUniversitiesChanged;
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        //LoadUniversities(); //inUniversitiesManager
        courseButtonSelectionTeacher.SetActive(false);
        courseButtonSelectionStudent.SetActive(false);

        courses.OnChange += OnCoursesChanged;
        universities.OnChange += OnUniversitiesChanged;
    }

    private void OnDestroy()
    {
        courses.OnChange -= OnCoursesChanged;
       // universities.OnChange += OnUniversitiesChanged;
    }

    private void OnCoursesChanged(SyncListOperation op, int index, Courses oldItem, Courses newItem, bool asServer)
    {
        if (op == SyncListOperation.Add)
        {
            SpawnCourses(newItem);
        }
    }

    private void OnUniversitiesChanged(SyncListOperation op, int index, Universities oldItem, Universities newItem, bool asServer)
    {
        if (op == SyncListOperation.Add)
        {
            //SpawnUniversities(newItem);
        }
    }
    #endregion

    private void Awake()
    {
        if (instance != null) { Debug.LogError(gameObject.name + " :Another course instance name"); }
        else { instance = this; }
    }

    #region Courses
    [Server]
    public void AddCourseFunction(string courseName, float coursePeriod, string courseDesc, Universities university)
    {
        Courses newCourse = new Courses
        {
            subjectName = courseName,
            period = (int)coursePeriod,
            description = courseDesc
        };

        List<Universities> universities = SaveManager.instance.LoadUniversityData() ?? new List<Universities>();
        Universities targetUniversity = universities.Find(u => u.universityName == university.universityName);

        if (targetUniversity != null)
        {
            targetUniversity.courses.Add(newCourse);
            SaveManager.instance.SaveUniversityData(universities);
            courses.Add(newCourse); //Add to clients
            SpawnCourseServerRpc(newCourse);
        }
        UniversitiesManager.instance.ShowUniversitiesText();

        Debug.Log("calling serverrpc");

    }

    [ServerRpc(RequireOwnership = false)]
    private void SpawnCourseServerRpc(Courses course)
    {
        SpawnCourseObserverRpc(course);
        Debug.Log("calling observerrpc");
    }

    [ObserversRpc]
    public void SpawnCourseObserverRpc(Courses course)
    {
        SpawnCourses(course); Debug.Log("calling local");
    }

    private void SpawnCourses(Courses courses)
    {
        Debug.Log($"Instantiating course prefab for: {courses.subjectName}");
        GameObject courseButton = Instantiate(coursePrefab, courseSpawnArea);
        TMP_Text courseText = courseButton.transform.Find("Frontplate/AnimatedContent/Text").GetComponentInChildren<TMP_Text>();
        courseText.text = courses.subjectName;
        courseButton.SetActive(true);
    }

    #endregion

    #region Universities
    private readonly HashSet<string> allSpawnedUniversities = new HashSet<string>();

    public GameObject SpawnUniversities(Universities university)
    {
        string normalizedUniversityName = university.universityName.Trim().ToLower();

        // Check if this university has already been spawned
        if (!allSpawnedUniversities.Contains(normalizedUniversityName))
        {
            allSpawnedUniversities.Add(normalizedUniversityName);

            GameObject universityButton = Instantiate(universityPrefab, universitySpawnArea);
            TMP_Text universityText = universityButton.transform.Find("Frontplate/AnimatedContent/Text").GetComponent<TMP_Text>();
            universityText.text = university.universityName;

            return universityButton;
        }

        return null; // or handle as needed if the university already exists
    }

    private Universities selectedUniversity; 

    public void LoadUniversities()
    {
        List<Universities> universities = SaveManager.instance.LoadUniversityData() ?? new List<Universities>();

        foreach (var university in universities)
        {
            GameObject universityButton = SpawnUniversities(university);
            universityButton.GetComponent<PressableButton>().OnClicked.AddListener(() =>
            {
                selectedUniversity = university;
            });
        }
    }

    private readonly HashSet<string> allSpawnedCourses = new HashSet<string>();
    [ServerRpc(RequireOwnership = false)]
    private void SpawnCoursesServerRpc()
    {
        SpawnCoursesForSelectedUniversity();
    }

    [ObserversRpc]
    public void SpawnCoursesForSelectedUniversity()
    {
        if (selectedUniversity != null)
        {
            // Clear any previously spawned courses if needed
            // allSpawnedCourses.Clear();
            //ClearCourses();

            foreach (var course in selectedUniversity.courses)
            {
                string normalizedCourseName = course.subjectName.Trim().ToLower();

                if (!allSpawnedCourses.Contains(normalizedCourseName))
                {
                    allSpawnedCourses.Add(normalizedCourseName);
                    SpawnCourses(course);
                }
            }
            courseButtonSelectionTeacher.SetActive(true);
            courseButtonSelectionStudent.SetActive(true);

        }
    }

    private List<Courses> registeredCourses;
    [ServerRpc(RequireOwnership = false)]
    private void UpdateCoursesServerRpc(Users teacher)
    {
        UpdateCoursesForSelectedUniversity(teacher);
    }

    [ObserversRpc]
    public void UpdateCoursesForSelectedUniversity(Users teacher)
    {
        if (selectedUniversity != null)
        {
            // Load the current teacher's data
            //teacher = SaveManager.instance.LoadTeacherData().FirstOrDefault(t => t.id == ServerClientLogin.instance.GetCurrentTeacherId());
            registeredCourses = teacher?.courses ?? new List<Courses>(); // Get registered courses

            // Clear previously spawned courses
            ClearCourses();

            // Spawn only unregistered courses
            foreach (var course in selectedUniversity.courses)
            {
                if (!registeredCourses.Any(rc => rc.subjectName == course.subjectName))
                {
                    SpawnCourses(course);
                }
            }

            courseButtonSelectionTeacher.SetActive(true);
            courseButtonSelectionStudent.SetActive(true);
        }
    }

    public void ClearCourses()
    {

        // Clear previous course buttons if necessary
        foreach (Transform child in courseSpawnArea)
        {
            Destroy(child.gameObject);
            //child.gameObject.SetActive(false);
        }
    }

    public void ClearSelectionAndPanels()
    {
        courseToggle.ResetSelections();
        universityToggle.ResetSelections();
        courseButtonSelectionTeacher.SetActive(false);
        courseButtonSelectionStudent.SetActive(false);
    }
    #endregion

    #region Getting Selection Names
    public List<Courses> GetSelectedCourses()
    {
        List<Courses> selectedCourses = new List<Courses>();

        foreach (int index in courseToggle.selectedIndices)
        {
            if (index >= 0 && index < courseToggle.Toggles.Count)
            {
                GameObject toggleGameObject = courseToggle.Toggles[index].gameObject;
                TMP_Text courseText = toggleGameObject.transform.Find("Frontplate/AnimatedContent/Text")?.GetComponent<TMP_Text>();

                if (courseText != null)
                {
                    string courseName = courseText.text;
                    selectedCourses.Add(new Courses { subjectName = courseName });
                    string courseNames = string.Join(", ", selectedCourses.Select(c => c.subjectName));
                }

            }
        }
        return selectedCourses;
    }


    public List<Universities> GetSelectedUniversities()
    {
        List<Universities> selectedUniversities = new List<Universities>();

        foreach (int index in universityToggle.selectedIndices)
        {
            if (index >= 0 && index < universityToggle.Toggles.Count)
            {
                GameObject toggleGameObject = universityToggle.Toggles[index].gameObject;
                TMP_Text universityText = toggleGameObject.transform.Find("Frontplate/AnimatedContent/Text")?.GetComponent<TMP_Text>();

                if (universityText != null)
                {
                    string universityName = universityText.text;
                    selectedUniversities.Add(new Universities { universityName = universityName });
                }
            }
        }
        return selectedUniversities;
    }

    #endregion

    #region Extras
    [Header("Selection Texts")]
    [SerializeField] TMP_Text TeacherUni;
    [SerializeField] TMP_Text TeacherCourses;
    [SerializeField] TMP_Text StudentUni;
    [SerializeField] TMP_Text StudentCourses;

    public void UpdateSelectedItemsDisplay()
    {
        List<Courses> selectedCourses = GetSelectedCourses();
        List<Universities> selectedUniversities = GetSelectedUniversities();

        // Create a string representation of the selected courses and universities
        string coursesString = selectedCourses.Count > 0
            ? string.Join(", ", selectedCourses.Select(c => c.subjectName))
            : "No Courses Selected";

        string universitiesString = selectedUniversities.Count > 0
            ? string.Join(", ", selectedUniversities.Select(u => u.universityName))
            : "No Universities Selected";

        Debug.Log($"Selected Universities: {string.Join(", ", selectedUniversities.Select(u => u.universityName))}");

        TeacherUni.text = universitiesString;
        TeacherCourses.text = coursesString;
        StudentUni.text = universitiesString;
        StudentCourses.text = coursesString;
    }

    public void CloseSelectionPanels()
    {
        UpdateSelectedItemsDisplay();
        if (UsersManager.instance.isTeacher)
        {
            TeacherPanel.SetActive(true);
            courseSelectionPanel.SetActive(false);
            universitySelectionPanel.SetActive(false);
            if (!UsersManager.instance.hasRegistered)
            {
                SpawnCoursesServerRpc();
            }
            else
            {
                var teacher = SaveManager.instance.LoadTeacherData().FirstOrDefault(t => t.id == ServerClientLogin.instance.GetCurrentTeacherId());
                UpdateCoursesServerRpc(teacher);
            }
        }
        else
        {
            SpawnCoursesServerRpc();
            StudentPanel.SetActive(true);
            courseSelectionPanel.SetActive(false);
            universitySelectionPanel.SetActive(false);
        }
    }

    public void ResetAllSelections()
    {
        courseToggle.ResetSelections();
        universityToggle.ResetSelections();
        TeacherPanel.SetActive(false);
        StudentPanel.SetActive(false);
    }
    #endregion

}
