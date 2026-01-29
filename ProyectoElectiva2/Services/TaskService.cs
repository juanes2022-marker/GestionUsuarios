using System;
using System.Linq;
using ProyectoElectiva2.Interface;
using ProyectoElectiva2.Models;

namespace ProyectoElectiva2.Services
{
    public class TaskService : ITaskServices
    {

        private List<TaskModel> tareas = new List<TaskModel>();

        public TaskService() { }

        public void AddTask(TaskModel task)
        {
            if (task == null) throw new ArgumentNullException(nameof(task));
            // assign id
            task.Id = tareas.Count == 0 ? 1 : tareas.Max(t => t.Id) + 1;
            if (task.Title == null) task.Title = string.Empty;
            if (task.Description == null) task.Description = string.Empty;
            tareas.Add(task);
        }

        public void DeleteTask(int Id)
        {
            var t = tareas.FirstOrDefault(x => x.Id == Id);
            if (t != null)
            {
                tareas.Remove(t);
            }
        }

        public IEnumerable<TaskModel> GetAllTasks()
        {
            // return a copy to avoid external modification
            return tareas.Select(t => new TaskModel
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                IsCompleted = t.IsCompleted
            }).ToList();
        }

        public TaskModel GetTask(int Id)
        {
            var t = tareas.FirstOrDefault(x => x.Id == Id);
            if (t == null) return null;
            return new TaskModel
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                IsCompleted = t.IsCompleted
            };
        }

        public void UpsateTask(TaskModel task)
        {
            if (task == null) throw new ArgumentNullException(nameof(task));
            var existing = tareas.FirstOrDefault(x => x.Id == task.Id);
            if (existing != null)
            {
                existing.Title = task.Title;
                existing.Description = task.Description;
                // preserve existing completion state unless explicitly changed
                existing.IsCompleted = task.IsCompleted;
            }
        }

        public void CompletarTarea(int taskId)
        {
            var t = tareas.FirstOrDefault(x => x.Id == taskId);
            if (t != null)
            {
                t.IsCompleted = true;
            }
        }
    }
}
