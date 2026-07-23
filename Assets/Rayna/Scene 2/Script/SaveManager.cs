using FishNet.Object;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class SaveManager : NetworkBehaviour
{
    public static SaveManager instance;
    private string teacherSavePath;
    private string studentSavePath;
    private string courseSavePath;
    private string universitySavePath;
    private string universityUsersPath;
    private string timetableSavePath;

    private void Awake()
    {
        if (instance != null) { Debug.LogError(gameObject.name + " :Another instance name"); }
        else { instance = this; }
        EnsureStreamingAssetsFolderExists();
        SetPaths();
    }

    #region Setting Paths
    private void SetPaths()
    {
        teacherSavePath = Path.Combine(Application.streamingAssetsPath, "TeacherData.json");
        studentSavePath = Path.Combine(Application.streamingAssetsPath, "StudentData.json");
        courseSavePath = Path.Combine(Application.streamingAssetsPath, "CourseData.json");
        universitySavePath = Path.Combine(Application.streamingAssetsPath, "UniversityData.json");
        universityUsersPath = Path.Combine(Application.streamingAssetsPath, "UniversityUsers.json");
        timetableSavePath = Path.Combine(Application.streamingAssetsPath, "TimetableData.json");
    }

    private void EnsureStreamingAssetsFolderExists()
    {
        string streamingAssetsFolderPath = Application.streamingAssetsPath;
        if (!Directory.Exists(streamingAssetsFolderPath))
        {
            Directory.CreateDirectory(streamingAssetsFolderPath);
        }
    }
    #endregion

    #region Users Save Data
    #region Teacher
    public void SaveTeacherData(List<Users> teachers)
    {
        UsersList usersList = new UsersList { teachers = teachers }; // Wrap it in a UsersList
        string json = JsonUtility.ToJson(usersList, true);
        File.WriteAllText(teacherSavePath, json);
    }

    public List<Users> LoadTeacherData()
    {
        if (File.Exists(teacherSavePath))
        {
            string json = File.ReadAllText(teacherSavePath);
            return JsonUtility.FromJson<UsersList>(json).teachers;
        }
        return new List<Users>();
    }
    #endregion

    #region Student
    public void SaveStudentData(List<Users> students)
    {
        UsersList usersList = new UsersList { students = students }; // Wrap in UsersList
        string json = JsonUtility.ToJson(usersList, true);
        File.WriteAllText(studentSavePath, json);
    }

    public List<Users> LoadStudentData()
    {
        if (File.Exists(studentSavePath))
        {
            string json = File.ReadAllText(studentSavePath);
            return JsonUtility.FromJson<UsersList>(json).students ?? new List<Users>();
        }
        return new List<Users>();
    }

    #endregion

    #region Teacher Student Save
    public bool ValidateTeacherLoginbool(string id, string password)
    {
        List<Users> teachers = LoadTeacherData();
        if (ServerClientLogin.instance.isFirstTimeLogin)
        {
            return teachers.Any(teacher => teacher.id == id);
        }
        else
        {
            return teachers.Any(teacher => teacher.id == id && teacher.password == password);
        }
    }

    public bool ValidateStudentLogin(string id, string password)
    {
        List<Users> students = LoadStudentData();
        if (ServerClientLogin.instance.isFirstTimeLogin)
        {
            return students.Any(student => student.id == id);
        }
        else
        {
            return students.Any(student => student.id == id && student.password == password);
        }
    }
    #endregion
    #endregion

    #region Universities Save Data
    #region University Data
    public void SaveUniversityData(List<Universities> universities)
    {
        UniversitiesList universitiesList = new UniversitiesList { universities = universities };
        string json = JsonUtility.ToJson(universitiesList, true);
        File.WriteAllText(universitySavePath, json);
    }

    public List<Universities> LoadUniversityData()
    {
        if (File.Exists(universitySavePath))
        {
            string json = File.ReadAllText(universitySavePath);
            return JsonUtility.FromJson<UniversitiesList>(json).universities;
        }
        return new List<Universities>();
    }
    #endregion

    #region University Users
    public void SaveUniversityUserList(List<UniversityUsers> universityUsers)
    {
        string json = JsonUtility.ToJson(new UniversityUsersList { uniUsers = universityUsers }, true);
        File.WriteAllText(universityUsersPath, json);
    }

    public List<UniversityUsers> LoadUniversityUserList()
    {
        if (File.Exists(universityUsersPath))
        {
            string json = File.ReadAllText(universityUsersPath);
            return JsonUtility.FromJson<UniversityUsersList>(json).uniUsers;
        }
        return new List<UniversityUsers>();
    }
    #endregion
    #endregion

    #region Timetable Data
    //chg
    public void SaveTimetableData(string userId, List<string> universityNames, string[,] timetableGrid, string[] days)
    {
        // Load existing timetable entries
        var existingEntries = LoadAllTimetableData();

        foreach (var universityName in universityNames)
        {
            var timetableData = new TimetableData(userId, universityName, timetableGrid, days);

            // Remove any existing entry for the same user and university
            existingEntries.RemoveAll(e => e.userId == userId && e.universityName == universityName);
            existingEntries.Add(timetableData);
        }

        // Save updated entries back to file
        TimetableDataList dataList = new TimetableDataList { timetableEntries = existingEntries };
        string json = JsonUtility.ToJson(dataList, true);
        File.WriteAllText(timetableSavePath, json);
    }



    public TimetableData LoadTimetableData(string userId, string universityName)
    {
        var allTimetables = LoadAllTimetableData();
        return allTimetables.FirstOrDefault(e => e.userId == userId && e.universityName == universityName);
    }


    private List<TimetableData> LoadAllTimetableData()
    {
        if (File.Exists(timetableSavePath))
        {
            string json = File.ReadAllText(timetableSavePath);
            return JsonUtility.FromJson<TimetableDataList>(json).timetableEntries ?? new List<TimetableData>();
        }
        return new List<TimetableData>();
    }
    #endregion

    #region Serialization
    [Serializable]
    private class UsersList
    {
        public List<Users> teachers;
        public List<Users> students;
    }

    [Serializable]
    private class UniversitiesList
    {
        public List<Universities> universities;
    }

    [Serializable]
    private class UniversityUsersList
    {
        public List<UniversityUsers> uniUsers;
    }
    #endregion
}

