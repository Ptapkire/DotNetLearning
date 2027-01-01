using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetLearning
{
    public partial class Teacher
    {

    }
    public partial class  Teacher
    {
            
    }

    public static class TeacherSubject
    {
        public static string SubjectName { get; set; } = "Engilsh";

        public static string getSubjectName()
        {
            return SubjectName;
        }
    }

    public abstract class TeacherAddress
    {

    }

    public interface ITeacher
    {
        void setTeacherDetails(int id, string name);
        string getTeacherName();
    }

    public sealed class TeacherContact
    {

    }
}
