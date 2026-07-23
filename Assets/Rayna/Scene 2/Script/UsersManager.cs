using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UsersManager : NetworkBehaviour
{
    public static UsersManager instance;

    [Header("Server")]
    [SerializeField] GameObject TeacherApprovalPrefab;
    [SerializeField] Transform TeacherApprovalSpawnArea;
    [SerializeField] GameObject StudentApprovalPrefab;
    [SerializeField] Transform StudentApprovalSpawnArea;

    [Header("Teacher")]
    [SerializeField] private TMP_InputField icNumTeacherInput;
    [SerializeField] private TMP_InputField userNameTeacherInput;
    [SerializeField] private TMP_InputField passwordTeacherInput;

    [SerializeField] GameObject FirstRegistrationPanel;
    public GameObject SecondRegistrationPanel;

    [Header("Student")]
    [SerializeField] private TMP_InputField userNameInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] GameObject StudentRegisterPanel;

    [SerializeField] TMP_Text RegistrationText;
    [SerializeField] GameObject WaitingPanel;

    [HideInInspector] public bool hasRegistered = false;

    private int studentCount = 0; 
    private int teacherCount = 0;
    bool isKeyingIC = false;
    bool isRegisteringFirstTime = true;
    private void Awake()
    {
        if (instance != null)
        { Debug.LogError(gameObject.name + " :Another instance name"); }
        else { instance = this; }
    }

    private void Start()
    {
        List<Users> existingStudents = SaveManager.instance.LoadStudentData();
        studentCount = existingStudents.Count;

        List<Users> existingTeachers = SaveManager.instance.LoadTeacherData();
        teacherCount = existingTeachers.Count;
    }

    #region Registering Functions

    #region Teacher Registration
    string userName;
    string icNumber;
    public void RegisterTeacherFirstFunction()
    {
        userName = userNameTeacherInput.text;
        string password = passwordTeacherInput.text;
        icNumber = icNumTeacherInput.text;
        List<Courses> courses = CoursesManager.instance.GetSelectedCourses();
        List<Universities> universities = CoursesManager.instance.GetSelectedUniversities();
        List<string> errorMessages = ValidateTeacherStudentRegistration(icNumber, userName, password);

        if (!hasRegistered)
        {
            if (errorMessages.Count > 0)
            {
                string combinedMessage = string.Join("\n", errorMessages);
                StartCoroutine(ClearErrorText(2f, combinedMessage, Color.red));
                return;
            }

            if (isRegisteringFirstTime)
            {
                RegisterTeacherServer(userName, icNumber, password);
            }
            else
            {
                RegisterTeacherServerRpc(userName, icNumber, password, courses, universities);
            }
        }
        else
        {
            RegisterTeacherServerRpc2(courses, universities);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void RegisterTeacherServer(string name, string ic, string password)
    {
        WaitingTextPanel();
        GameObject ApproveTeacherButton = Instantiate(TeacherApprovalPrefab, TeacherApprovalSpawnArea);
        Transform textDetailsTransform = ApproveTeacherButton.transform.Find("TextDetails");
        TMP_Text textDetails = textDetailsTransform.GetComponent<TMP_Text>();

        string details = $"Name: {name}\nIC: {ic}";
        textDetails.text = details;

        Button ApproveButton = ApproveTeacherButton.transform.Find("ApproveBtn").GetComponent<Button>();
        ApproveButton.onClick.AddListener(() => {
            OpenPanelAfterServer(true);
            Destroy(ApproveTeacherButton);
        });

        Button DeclineButton = ApproveTeacherButton.transform.Find("DeclineBtn").GetComponent<Button>();
        DeclineButton.onClick.AddListener(() => {
            OpenPanelAfterServer(false);
            Destroy(ApproveTeacherButton);
        });
    }

    [ObserversRpc]
    private void OpenPanelAfterServer(bool isapprove)
    {
        if (isapprove)
        {
            isRegisteringFirstTime = false;
            WaitingPanel.SetActive(false);
            SecondRegistrationPanel.SetActive(true);
        }
        else
        {
            WaitingPanel.SetActive(false);
            ServerClientLogin.instance.clientLoginPanel.SetActive(true); 
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void RegisterTeacherServerRpc(string name, string ic, string password, List<Courses> selectedCourses, List<Universities> selectedUniversities)
    {
        string teacherId = GenerateTeacherID();  // Only used for new teachers
        List<Users> existingTeachers = SaveManager.instance.LoadTeacherData();

        // Register new teacher logic
        Teacher newTeacher = new Teacher
        {
            id = teacherId,
            userName = name,
            password = password,
            roleString = UsersRoles.Teacher.ToString(),
            icNumber = ic,
            courses = selectedCourses,
            universities = selectedUniversities,
        };


        existingTeachers.Add(newTeacher);
        SaveManager.instance.SaveTeacherData(existingTeachers);
        Debug.Log($"Registered new teacher with ID: {teacherId}");

        foreach (var university in selectedUniversities)
        {
            RegisterUserInUniversity(newTeacher, university.universityName);
        }
        ServerClientLogin.instance.SetCurrentTeacherId(teacherId);

        UniversitiesManager.instance.DisplayRegisteredUniObservers(newTeacher);
        hasRegistered = true;
        ResetInputFields();
        CoursesManager.instance.ClearCourses();

    }

    [ServerRpc(RequireOwnership = false)]
    private void RegisterTeacherServerRpc2(List<Courses> selectedCourses, List<Universities> selectedUniversities)
    {
        List<Users> existingTeachers = SaveManager.instance.LoadTeacherData();
        Debug.Log($"Loaded {existingTeachers.Count} teachers.");
        string currentTeacherId = ServerClientLogin.instance.GetCurrentTeacherId();
        Debug.Log($"Current Teacher ID: {currentTeacherId}");
        Users existingTeacher = existingTeachers.FirstOrDefault(t => t.id == currentTeacherId);
        if (existingTeacher != null)
        {
            Debug.Log($"Updating existing teacher with ID: {existingTeacher.id}");

            // Update courses and universities
            foreach (var course in selectedCourses)
            {
                if (!existingTeacher.courses.Any(c => c.subjectName == course.subjectName))
                {
                    existingTeacher.courses.Add(course);
                    Debug.Log($"Added course: {course.subjectName} to teacher ID: {existingTeacher.id}");
                }
            }

            foreach (var university in selectedUniversities)
            {
                if (!existingTeacher.universities.Any(u => u.universityName == university.universityName))
                {
                    existingTeacher.universities.Add(university);
                    Debug.Log($"Added university: {university.universityName} to teacher ID: {existingTeacher.id}");
                }
            }

            SaveManager.instance.SaveTeacherData(existingTeachers);
            UniversitiesManager.instance.DisplayRegisteredUniObservers(existingTeacher);
            
        }
    }
    #endregion

    #region Student Registration
    public void RegisterStudentFunction()
    {
        isRegisteringFirstTime = false;
        userName = userNameInput.text;
        string password = passwordInput.text;
        List<Courses> selectedCourses = CoursesManager.instance.GetSelectedCourses();
        List<Universities> selectedUniversities = CoursesManager.instance.GetSelectedUniversities();

        List<string> errorMessages = ValidateTeacherStudentRegistration(null,userName, password);

        if (errorMessages.Count > 0)
        {
            string combinedMessage = string.Join("\n", errorMessages);
            StartCoroutine(ClearErrorText(2f, combinedMessage, Color.red));
            return;
        }
        RegisterStudentServerRpc(userName, password, selectedCourses, selectedUniversities);
    }

    [ServerRpc(RequireOwnership = false)]
    private void RegisterStudentServerRpc(string userName,string password, List<Courses> selectedCourses, List<Universities> selectedUniversities)
    {
        WaitingTextPanel();
        GameObject ApproveStudentButton = Instantiate(StudentApprovalPrefab, StudentApprovalSpawnArea);

        Transform textDetailsTransform = ApproveStudentButton.transform.Find("Scroll View/Viewport/Content/TextDetails");
        TMP_Text textDetails = textDetailsTransform.GetComponent<TMP_Text>();
        string universityCode = $"U{selectedUniversities[0].universityName.Substring(1, 1)}";
        string studentId = GenerateStudentID(universityCode);


        string courseNames = string.Join(", ", selectedCourses.Select(c => c.subjectName));
        string universityNames = string.Join(", ", selectedUniversities.Select(u => u.universityName));
        string details = $"Name: {userName}\nCourses: {courseNames}\nUniversities: {universityNames}";
        textDetails.text = details;

        Button ApproveButton = ApproveStudentButton.transform.Find("ApproveBtn").GetComponent<Button>();
        ApproveButton.onClick.AddListener(() => {
            RegisterStudent(studentId,userName, password, selectedCourses, selectedUniversities);
            TimetablesManager.instance.DisplayPanelsAndTextStudent(studentId, universityNames);
            TimetablesManager.instance.GenerateStudentFunctionObservevr(studentId/*, university.universityName*/);
            OpenPanelAfterServerStudent(true);
            Destroy(ApproveStudentButton);
        });

        Button DeclineButton = ApproveStudentButton.transform.Find("DeclineBtn").GetComponent<Button>();
        DeclineButton.onClick.AddListener(() => {
            OpenPanelAfterServerStudent(false);
            Destroy(ApproveStudentButton);
        });
    }

    private void RegisterStudent(string studentId,string userName, string password, List<Courses> selectedCourses, List<Universities> selectedUniversities)
    {
        List<Users> existingStudents = SaveManager.instance.LoadStudentData();
        
        Users newStudent = new Users
        {
            id = studentId,
            userName = userName,
            password = password,
            roleString = UsersRoles.Student.ToString(), 
            courses = selectedCourses, 
            universities = selectedUniversities,
        };
        existingStudents.Add(newStudent);
        SaveManager.instance.SaveStudentData(existingStudents);
        foreach (var university in selectedUniversities)
        {
            RegisterUserInUniversity(newStudent, university.universityName);
            //TimetablesManager.instance.GenerateStudentFunctionObservevr(newStudent.id/*, university.universityName*/);
        }
        ResetInputFields();
    }

    [ObserversRpc]
    private void OpenPanelAfterServerStudent(bool isapprove)
    {
        if (isapprove)
        {
            WaitingPanel.SetActive(false);
            ServerClientLogin.instance.clientLoginPanel.SetActive(false);
        }
        else
        {
            WaitingPanel.SetActive(false);
            ServerClientLogin.instance.clientLoginPanel.SetActive(true);
        }
    }
    #endregion

    #region Functions for registering
    private void RegisterUserInUniversity(Users user, string universityName)
    {
        List<UniversityUsers> universityUsersList = SaveManager.instance.LoadUniversityUserList();
        UniversityUsers universityUsers = universityUsersList.FirstOrDefault(u => u.universityName == universityName);

        if (universityUsers == null)
        {
            universityUsers = new UniversityUsers
            {
                universityName = universityName,
                students = new List<Users>(),
                teachers = new List<Users>() 
            };
            universityUsersList.Add(universityUsers); 
        }

        if (user is Teacher teacher)
        {
            universityUsers.teachers.Add(teacher);
        }
        else
        {
            universityUsers.students.Add(user); 
        }
        SaveManager.instance.SaveUniversityUserList(universityUsersList);
    }

    #region Getting Unique ID
    private List<string> availableStudentIDs = new List<string>();
    private List<string> availableTeacherIDs = new List<string>();
    private string GenerateStudentID(string universityCode)
    {
        if (availableStudentIDs.Count > 0)
        {
            string reusedID = availableStudentIDs[0];
            availableStudentIDs.RemoveAt(0); 
            return reusedID; 
        }

        studentCount++;
        return $"{universityCode}{studentCount:D5}";
    }

    private string GenerateTeacherID()
    {
        if (availableTeacherIDs.Count > 0)
        {
            string reusedID = availableTeacherIDs[0];
            availableTeacherIDs.RemoveAt(0); 
            return reusedID; 
        }

        teacherCount++; 
        return $"T{teacherCount:D6}";
    }
    #endregion
    #endregion

    [ObserversRpc]
    private void WaitingTextPanel()
    {
        WaitingPanel.SetActive(true);
        FirstRegistrationPanel.SetActive(false);
        StudentRegisterPanel.SetActive(false);
    }


    private List<string> ValidateTeacherStudentRegistration(string icNumber, string userName, string password)
    {
        List<string> errorMessages = new List<string>();

        #region TeacherErrorText
        if (isRegisteringFirstTime)
        {
            if (string.IsNullOrEmpty(userName))
            {
                errorMessages.Add("Please enter a username.");
            }
            if (string.IsNullOrEmpty(password))
            {
                errorMessages.Add("Please enter a password.");
            }
            if (string.IsNullOrEmpty(icNumber))
            {
                errorMessages.Add("Please enter a password.");
            }
        }
        else
        {
            List<Courses> selectedCourses = CoursesManager.instance.GetSelectedCourses();
            if (selectedCourses == null || selectedCourses.Count == 0)
            {
                errorMessages.Add("Please select at least one course.");
            }
            List<Universities> selectedUniversities = CoursesManager.instance.GetSelectedUniversities();
            if (selectedUniversities == null || selectedUniversities.Count == 0)
            {
                errorMessages.Add("Please select at least one university.");
            }
        }
        #endregion

        #region StudentErrorText
        if (!isTeacher)
        {
            if (string.IsNullOrEmpty(userName))
            {
                errorMessages.Add("Please enter a username.");
            }
            if (string.IsNullOrEmpty(password))
            {
                errorMessages.Add("Please enter a password.");
            }
            List<Courses> selectedCourses = CoursesManager.instance.GetSelectedCourses();
            if (selectedCourses == null || selectedCourses.Count == 0)
            {
                errorMessages.Add("Please select at least one course.");
            }
            List<Universities> selectedUniversities = CoursesManager.instance.GetSelectedUniversities();
            if (selectedUniversities == null || selectedUniversities.Count == 0)
            {
                errorMessages.Add("Please select at least one university.");
            }
        }
        #endregion

        return errorMessages;
    }
    #endregion

    #region Extra Functions
    [HideInInspector] public bool isTeacher = false;
    public void isTeacherRole(bool teacher)
    {
        isTeacher = teacher;
        if (isTeacher) {
            CoursesManager.instance.universityToggle.AllowSwitchOff = true;
            CoursesManager.instance.universityToggle.AllowMultipleSelection = true;
        }
    }

    public void ResetInputFields()
    {
        if (!hasRegistered)
        {
            icNumTeacherInput.text = string.Empty;
            userNameInput.text = string.Empty;
            passwordInput.text = string.Empty;
            userNameTeacherInput.text = string.Empty;
            passwordTeacherInput.text = string.Empty;
            isTeacher = false;
        }
        CoursesManager.instance.ResetAllSelections();
    }


    private IEnumerator ClearErrorText(float delay, string text, Color color)
    {
        if(isRegisteringFirstTime)
        {
            RegistrationText.text = text;
            RegistrationText.color = color;
            yield return new WaitForSeconds(delay);
            RegistrationText.text = "";
            isRegisteringFirstTime = false;
        }
    }

    #endregion
}
