using FishNet.Object;
using FishNet.Object.Synchronizing;
using MixedReality.Toolkit.UX;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UniversitiesManager : NetworkBehaviour
{
    #region Inspector Attributes
    public static UniversitiesManager instance;

    [Header("Server")]
    [Header("Input Fields")]
    [SerializeField] private TMP_InputField universityNameInput;
    [SerializeField] private TMP_InputField universityAddressInput;
    [SerializeField] private TMP_InputField universityDescriptionInput;

    [Header("Spawnning")]
    [SerializeField] private GameObject UniversityServerPrefab;
    [SerializeField] Transform UniversityServerSpawnArea;

    [Header("View Details")]
    [SerializeField] TMP_Text UniversityDetails;
    [SerializeField] TMP_Text UniversityTitleDetails;

    [Header("Course Details")]
    [SerializeField] private TMP_InputField courseNameInput;
    [SerializeField] private TMP_InputField coursePeriodInput;
    [SerializeField] private TMP_InputField courseDescriptionInput;

    [Header("Handling Panels")]
    [SerializeField] GameObject DetailPanel;
    [SerializeField] GameObject RegisterUniversitiesPanel;

    [Header("Client")]
    [SerializeField] private GameObject UniversityPrefab;
    [SerializeField] Transform UniversitySpawnArea;
    public GameObject UniversitiesPanel;

    [Header("Client View Details")]
    [SerializeField] GameObject UniversityDetailPanel;
    [SerializeField] GameObject UniversityDesPrefab;
    [SerializeField] GameObject UniversityDesPrefabSpawnArea;
    [SerializeField] TMP_Text UniversityClientTitleDetails;

    [Header("Panels")]
    [SerializeField] GameObject BeforeLoginUniversitiesPanel;
    [SerializeField] GameObject AfterLoginUniversitiesPanel;
    [SerializeField] PressableButton TTBtnUni;


    private Universities selectedUniversity;

    private readonly SyncList<Universities> universities = new SyncList<Universities>();
    #endregion

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError(gameObject.name + " :Another Uni instance name");
        }
        else
        {
            instance = this;
        }
    }

    #region Networking Stuff
    public override void OnStartServer()
    {
        base.OnStartServer();
        LoadUniversities();
        universities.OnChange += OnUniversitiesChanged;
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        CoursesManager.instance.LoadUniversities();
        UniversitiesPanel.SetActive(true);
        universities.OnChange += OnUniversitiesChanged;
    }

    public void OnUniversitiesChanged(SyncListOperation op, int index, Universities oldItem, Universities newItem, bool asServer)
    {
        if (op == SyncListOperation.Add)
        {
            CreateUniversityButton(newItem);
            CoursesManager.instance.SpawnUniversities(newItem);
        }
    }
    #endregion

    #region Loading Uni
    private void LoadUniversities()
    {
        List<Universities> loadedUniversities = SaveManager.instance.LoadUniversityData() ?? new List<Universities>();
        universities.Clear();
        universities.AddRange(loadedUniversities);

        foreach (var university in loadedUniversities)
        {
            CreateUniversityButton(university);
        }
    }
    #endregion

    #region Adding Universities in data
    public void AddUniversityFunction()
    {
        AddUniversityServerRPC(universityNameInput.text, universityAddressInput.text, universityDescriptionInput.text); ;
    }

    [Server]
    private void AddUniversityServerRPC(string universityName, string universityAddress, string universityDesc)
    {
        Universities newUniversity = new Universities
        {
            universityName = universityName,
            place = universityAddress,
            description = universityDesc,
            courses = new List<Courses>()
        };

        if (!universities.Any(u => u.universityName == newUniversity.universityName))
        {
            universities.Add(newUniversity);
            SaveManager.instance.SaveUniversityData(new List<Universities>(universities));
        }
        ResetInputField();
    }
    #endregion

    private Dictionary<string, GameObject> universityPrefabInstances = new Dictionary<string, GameObject>();

    #region Creating Uni Btn
    private void CreateUniversityButton(Universities university)
    {
        GameObject universityButtonServer = Instantiate(UniversityServerPrefab, UniversityServerSpawnArea);
        GameObject universityButtonClient = Instantiate(UniversityPrefab, UniversitySpawnArea);

        universityPrefabInstances[university.universityName] = universityButtonClient;

        #region Server Side
        //Changing text
        TMP_Text uniBtnTextServer = universityButtonServer.transform.GetComponentInChildren<TMP_Text>();
        uniBtnTextServer.text = university.universityName;


        //Outline
        UniversitiesButtonHandler buttonHandler = universityButtonServer.GetComponent<UniversitiesButtonHandler>();
        Button button = universityButtonServer.GetComponent<Button>();
        button.onClick.AddListener(() =>
        { buttonHandler.universityName = university.universityName; buttonHandler.OnButtonClick(); selectedUniversity = university;});
        #endregion

        #region Client Side
        TMP_Text uniBtnTextClient = universityButtonClient.transform.Find("Text").GetComponent<TMP_Text>();
        uniBtnTextClient.text = university.universityName;

        universityButtonClient.GetComponent<PressableButton>().OnClicked.AddListener(() =>
        {
            selectedUniversity = university;
            UniversityDetailPanel.SetActive(true);
            UniversitiesPanel.SetActive(false);
            ShowUniversityDetailsClient();
        });
        #endregion
    }
    #endregion

    #region University Details
    private void ShowUniversityDetails()
    {
        if (UniversitiesButtonHandler.activeButton != null)
        {
            DetailPanel.SetActive(true);
            RegisterUniversitiesPanel.SetActive(false);

            ShowUniversitiesText();
        }
    }

    public void ShowUniversitiesText()
    {
        selectedUniversity = SaveManager.instance.LoadUniversityData()
                .FirstOrDefault(u => u.universityName == UniversitiesButtonHandler.activeButton.GetUniversityName());

        if (selectedUniversity != null)
        {
            UniversityTitleDetails.text = "Viewing: " + selectedUniversity.universityName;

            string details = $"Name: {selectedUniversity.universityName}\n" +
                             $"Address: {selectedUniversity.place}\n" +
                             $"Description: {selectedUniversity.description}\n\n" +
                             $"Courses:\n";

            foreach (Courses course in selectedUniversity.courses)
            {
                details += $"name: {course.subjectName}\n" +
                           $"description: {course.description}\n\n";
            }

            UniversityDetails.text = details;
        }
    }

    public void ShowUniversityDetailsClient()
    {

        GameObject UnidesPrefab = Instantiate(UniversityDesPrefab, UniversityDesPrefabSpawnArea.transform);
        TMP_Text uniclientdetailtext = UnidesPrefab.GetComponent<TMP_Text>();
        if (selectedUniversity != null)
        {

            UniversityClientTitleDetails.text = "Viewing: " + selectedUniversity.universityName;

            string details = $"Name: {selectedUniversity.universityName}\n" +
                             $"Address: {selectedUniversity.place}\n" +
                             $"Description: {selectedUniversity.description}\n\n" +
                             $"Courses:\n";

            foreach (Courses course in selectedUniversity.courses)
            {
                details += $"name: {course.subjectName}\n" +
                           $"description: {course.description}\n\n";
            }

            uniclientdetailtext.text = details;
        }

    }
    #endregion

    #region University Course
    public void AddUniversityCourses()
    {
        if (selectedUniversity != null)
        {
            string courseName = courseNameInput.text;
            float coursePeriod = float.Parse(coursePeriodInput.text);
            string courseDesc = courseDescriptionInput.text;

            CoursesManager.instance.AddCourseFunction(courseName, coursePeriod, courseDesc, selectedUniversity);
        }
        ResetInputField();
    }

    #endregion

    #region Showing Registered Text
    [ObserversRpc]
    public void DisplayRegisteredUniObservers(Users teacher)
    {
        DisplayRegisteredUniversities(teacher);
    }

    public void DisplayRegisteredUniversities(Users teacher)
    {
        UniversitiesPanel.SetActive(true);
        UsersManager.instance.SecondRegistrationPanel.SetActive(false);
        BeforeLoginUniversitiesPanel.SetActive(false);
        AfterLoginUniversitiesPanel.SetActive(true);

        foreach (var university in teacher.universities)
        {
            if (universityPrefabInstances.TryGetValue(university.universityName, out var universityButton))
            {
                TMP_Text universityText = universityButton.transform.Find("RegisteredText").GetComponent<TMP_Text>();
                universityText.gameObject.SetActive(true);
                universityText.text = "Registered";
            }

            // Adding button for each university to view its timetable
            PressableButton ViewUniversityBtn = AfterLoginUniversitiesPanel.transform.Find("View Timetable").GetComponent<PressableButton>();
            ViewUniversityBtn.OnClicked.AddListener(() =>
            {
                
                UniversitiesPanel.SetActive(false);
                Debug.Log(university.universityName + " :universiy Name");
                TimetablesManager.instance.LoadUniversitiesForCurrentTeacher(teacher.id);
            });

            PressableButton RegisterBtn = AfterLoginUniversitiesPanel.transform.Find("Register").GetComponent<PressableButton>();
            RegisterBtn.OnClicked.AddListener(() =>
            {
                UsersManager.instance.hasRegistered = true;
                UniversitiesPanel.SetActive(false);
                CoursesManager.instance.TeacherPanel.SetActive(true);
                CoursesManager.instance.ClearCourses();
                CoursesManager.instance.ClearSelectionAndPanels();
            });

            TTBtnUni.OnClicked.AddListener(() => { TimetablesManager.instance.GetSelectedUniversitiesForTeacher(teacher.id); });
        }
    }
    #endregion

    #region Extras
    public void ResetInputField()
    {
        universityNameInput.text = string.Empty;
        universityAddressInput.text = string.Empty;
        universityDescriptionInput.text = string.Empty;

        courseNameInput.text = string.Empty;
        courseDescriptionInput.text = string.Empty;
        coursePeriodInput.text = string.Empty;
    }
    #endregion
}