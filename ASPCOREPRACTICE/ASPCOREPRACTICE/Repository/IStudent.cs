using ASPCOREPRACTICE.Models;

namespace ASPCOREPRACTICE.Repository
{
    public interface IStudent
    {
        List<StudentModel> getAllStudents();
        StudentModel getStudentById(int id);
    }
}
