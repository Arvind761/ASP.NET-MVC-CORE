using ASPCOREPRACTICE.Models;

namespace ASPCOREPRACTICE.Repository
{
    public class StudentRepository : IStudent
    {
        public List<StudentModel> getAllStudents()
        {
            return DataSource();
        }

        public StudentModel getStudentById(int id)
        {
            return DataSource().Where(x => x.Sid == id).FirstOrDefault();
        }

        private List<StudentModel> DataSource()
        {
            return new List<StudentModel>
            {
                new StudentModel{ Sid=101,Name="Arvind",Gender="Male",Age=23},
                new StudentModel{ Sid=102,Name="Rahul",Gender="Male",Age=23},
                new StudentModel{ Sid=103,Name="Piyush",Gender="Male",Age=43},
                new StudentModel{ Sid=104,Name="Radha",Gender="FeMale",Age=16},
                new StudentModel{ Sid=105,Name="Rajni",Gender="FeMale",Age=22},
            };
        }
    }
}
