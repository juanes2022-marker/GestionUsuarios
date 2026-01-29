using ProyectoElectiva2.Models;

namespace ProyectoElectiva2.Interface
{
    public interface ITaskServices
    {
        void AddTask(TaskModel task);
        IEnumerable<TaskModel> GetAllTasks();
        TaskModel GetTask(int Id);
        void CompletarTarea(int taskId);

        void UpsateTask(TaskModel task);
        void DeleteTask(int Id);
    }
}
