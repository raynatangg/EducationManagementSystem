using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using UnityEngine;

public enum UsersRoles
{
    Unregistered,
    Teacher,
    Student
}

[Serializable]
public class Users
{
    public string id;
    public string userName;
    public string password;
    public string roleString;
    public List<Courses> courses = new List<Courses>();
    public List<Universities> universities = new List<Universities>();

}

[Serializable]
public class Teacher : Users
{
    public string icNumber; // Only for teachers
}

[Serializable]
public class Courses
{
    public string subjectName;
    public int period;
    public string description;
}

[Serializable]
public class Universities
{
    public string universityName;
    public string place;
    public string description;
    public List<Courses> courses = new List<Courses>();
}

[Serializable]
public class UniversityUsers
{
    public string universityName;
    public List<Users> students = new List<Users>();
    public List<Users> teachers = new List<Users>();
}

[Serializable]
public class TimetableSlot
{
    public string day;
    public List<string> timeSlots; // This can hold course names for each time slot

    public TimetableSlot()
    {
        day = string.Empty;
        timeSlots = new List<string>();
    }


    public TimetableSlot(string day, List<string> timeSlots)
    {
        this.day = day;
        this.timeSlots = timeSlots;
    }
}

[Serializable]
public class TimetableData
{
    public string userId;
    public string universityName;
    public List<TimetableSlot> timetableSlots; // List of timetable slots by day

    public TimetableData(string userId, string universityName, string[,] timetableGrid, string[] days)
    {
        this.userId = userId;
        this.universityName = universityName;
        this.timetableSlots = new List<TimetableSlot>();

        // Convert 2D array to timetable slots
        for (int i = 0; i < timetableGrid.GetLength(0); i++)
        {
            var daySlots = new List<string>();
            for (int j = 0; j < timetableGrid.GetLength(1); j++)
            {
                daySlots.Add(timetableGrid[i, j] ?? ""); // Fill with course names or empty
            }
            timetableSlots.Add(new TimetableSlot(days[i], daySlots)); // Use days array here
        }
    }


    // Method to convert List back to 2D array when loading
    public string[,] GetTimetableGrid()
    {
        var result = new string[timetableSlots.Count, timetableSlots[0].timeSlots.Count];
        for (int i = 0; i < timetableSlots.Count; i++)
        {
            for (int j = 0; j < timetableSlots[i].timeSlots.Count; j++)
            {
                result[i, j] = timetableSlots[i].timeSlots[j];
            }
        }
        return result;
    }
}

[Serializable]
public class TimetableDataList
{
    public List<TimetableData> timetableEntries;
}



