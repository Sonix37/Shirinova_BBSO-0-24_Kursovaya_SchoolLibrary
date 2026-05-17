using SchoolLibrary.Web.Models;

namespace SchoolLibrary.Web.Services;

public interface IStudentService
{
    Task<List<Student>> GetAllStudentsAsync();
    Task AddStudentAsync(Student student);
    Task<Student?> GetStudentByIdAsync(int id);
}