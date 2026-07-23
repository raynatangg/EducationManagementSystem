using FishNet.Object;
using TMPro;
using UnityEngine;
using System.Collections;
using System.Linq;

public class ServerClientLogin : NetworkBehaviour
{
    public static ServerClientLogin instance;
    [Header("Server")]
    [SerializeField] TMP_InputField nameServerInput;
    [SerializeField] TMP_InputField passwordServerInput;

    [SerializeField] GameObject ServerLoginPanel;
    [SerializeField] GameObject SelectRegisterPanel;
    [SerializeField] TMP_Text ErrorText;

    [Header("Client")]
    [SerializeField] TMP_InputField idInput;
    [SerializeField] TMP_InputField passwordInput;

    [SerializeField] TMP_Text ErrorClientText1;
    [SerializeField] TMP_Text ErrorClientText2;
    [SerializeField] public GameObject clientLoginPanel;

    [Header("Panels")]
    [SerializeField] GameObject BeforeIdLogin;
    [SerializeField] GameObject AfterIdLogin;

    [HideInInspector] public bool isClient = false;

    [HideInInspector] public bool isFirstTimeLogin = true;
    public override void OnStartServer()
    {
        base.OnStartServer();
        isClient = false;
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        isClient = true;
    }
    private void Awake()
    {
        if (instance != null) { Debug.LogError(gameObject.name + " :Another server client instance name"); }
        else { instance = this; }
    }

    public void LoginButton()
    {
        string nameSV = nameServerInput.text;
        string pwdSV = passwordServerInput.text;

        if (IsServer)
        {
            LoginServerRpc(nameSV, pwdSV);
        }
    }

    #region Server Login
    [Server]
    private void LoginServerRpc(string name, string pwd)
    {
        if (name == "AdminID" && pwd == "AdminPassword")
        {
            ServerLoginPanel.SetActive(false);
            SelectRegisterPanel.SetActive(true);
            ResetInputFields();
            ErrorText.text = "";
        }
        else
        {

            StartCoroutine(ClearErrorText(ErrorText, 2f, "Invalid ID or Password", Color.red));
        }
    }
    #endregion

    #region Client Login
    private string currentTeacherId;
    private string currentStudentId;

    public void LoginClientFunction()
    {
        string id = idInput.text;
        string pwd = passwordInput.text;
        ClientObserverRpc(id, pwd);
        SetCurrentTeacherId(id);
    }

    [ServerRpc(RequireOwnership = false)]
    private void ClientObserverRpc(string id, string pwd)
    {
        if (isFirstTimeLogin)
        {
            if (SaveManager.instance.ValidateStudentLogin(id, null) || SaveManager.instance.ValidateTeacherLoginbool(id, null))
            {
                FirstTimeLoginPanels();
                isFirstTimeLogin = false;
            }
            else
            {
                StartCoroutine(ClearErrorText(ErrorClientText1, 2f, "Invalid ID", Color.red));
            }
        }
        else
        {
            if (SaveManager.instance.ValidateStudentLogin(id, pwd))
            {
                StartCoroutine(ClearErrorText(ErrorClientText2, 2f, "Login successful!", Color.green));
                var student = SaveManager.instance.LoadStudentData().FirstOrDefault(s => s.id == id);
                if (student != null && student.universities.Count > 0)
                {
                    var universityNames = student.universities.Select(u => u.universityName).ToList();
                    TimetablesManager.instance.DisplayPanelsAndTextStudent(student.id, universityNames.First());
                    TimetablesManager.instance.GenerateStudentFunctionObservevr(student.id/*, universityNames.First()*/);
                }
                
                StudentValidation();
               
            }
            else if (SaveManager.instance.ValidateTeacherLoginbool(id, pwd))
            {
                Debug.Log("Here");
                var teacher = SaveManager.instance.LoadTeacherData().FirstOrDefault(t => t.id == id);
                TeacherValidation(teacher);
                UniversitiesManager.instance.DisplayRegisteredUniObservers(teacher);
            }
            else
            {
                StartCoroutine(ClearErrorText(ErrorClientText2, 2f, "Invalid password.", Color.red));
            }
        }


    }
    #endregion

    [ObserversRpc]
    private void FirstTimeLoginPanels()
    {
        BeforeIdLogin.SetActive(false);
        AfterIdLogin.SetActive(true);
        isFirstTimeLogin = false;
    }

    [ObserversRpc]
    private void StudentValidation()
    {
        UsersManager.instance.isTeacher = false;
        clientLoginPanel.SetActive(false);
        TimetablesManager.instance.timetablePanel.SetActive(true); 
    }

    [ObserversRpc]
    private void TeacherValidation(Users teacher)
    {
        if (teacher != null)
        {
            UsersManager.instance.isTeacher = true;
            UsersManager.instance.hasRegistered = true;
            Debug.Log(UsersManager.instance.hasRegistered);
            SetCurrentTeacherId(teacher.id);
            Debug.Log(teacher.id);
            StartCoroutine(ClearErrorText(ErrorClientText2, 2f, "Login successful!", Color.green));
            clientLoginPanel.SetActive(false);
            

        }
    }

    public void CloseButtonforSelectionPanel()
    {
        CoursesManager.instance.TeacherPanel.SetActive(false);
        if (UsersManager.instance.hasRegistered)
        {
            UniversitiesManager.instance.UniversitiesPanel.SetActive(true);
        }
        else
        {
            clientLoginPanel.SetActive(true);
        }
    }

    #region Extras
    private void ResetInputFields()
    {
        //idInput.text = string.Empty;
        passwordInput.text = string.Empty;
        nameServerInput.text = string.Empty;
        passwordServerInput.text = string.Empty;
    }

    private IEnumerator ClearErrorText(TMP_Text textbox, float delay, string text, Color color)
    {
        textbox.text = text;
        textbox.color = color;
        yield return new WaitForSeconds(delay);

        if (isClient)
        {
            textbox.text = text;
            textbox.color = color;
            yield return new WaitForSeconds(delay);
        }
        ResetInputFields();

    }

    public void SetCurrentTeacherId(string teacherId)
    {
        currentTeacherId = teacherId;
    }

    public string GetCurrentTeacherId()
    {
        Debug.Log("current id: "+ currentTeacherId);
        return currentTeacherId;
    }

    public void SetCurrentStudentId(string studentId)
    {
        currentStudentId = studentId;
    }

    public string GetCurrentStudentId()
    {
        Debug.Log("current id: " + currentStudentId);
        return currentStudentId;
    }

    #endregion
}
