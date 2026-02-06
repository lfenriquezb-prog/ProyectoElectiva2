using ProyectoElectiva2.Models;

namespace ProyectoElectiva2.Interface
{

    public interface ITaskServices
    {
        void AddTask(TaskModel task);
        IEnumerable<TaskModel> GetAllTasks();
        TaskModel GetTask(int id);
        void UpdateTask(TaskModel task);
        void DeleteTask(int id);
        void MarkAsCompleted(int id); // ← Agrega esta línea
    }

}
