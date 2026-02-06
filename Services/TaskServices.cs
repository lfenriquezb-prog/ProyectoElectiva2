using System;
using System.Collections.Generic;
using System.Linq;
using ProyectoElectiva2.Interface;
using ProyectoElectiva2.Models;

namespace ProyectoElectiva2.Services
{
    public class TaskServices : ITaskServices
    {
        // In-memory storage for tasks (simple implementation for demo/testing)
        private static readonly List<TaskModel> _tasks = new();
        private static int _nextId = 1;

        public void AddTask(TaskModel task)
        {
            if (task == null) throw new ArgumentNullException(nameof(task));

            // assign an Id
            task.Id = _nextId++;

            // ensure title/description are not null
            task.Title = task.Title ?? string.Empty;
            task.Description = task.Description ?? string.Empty;

            // default new tasks to pending (IsCompleted = false) unless explicitly set
            // (bool default is false, so no change needed)

            _tasks.Add(task);
        }

        public void DeleteTask(int id)
        {
            var existing = _tasks.FirstOrDefault(t => t.Id == id);
            if (existing != null)
            {
                _tasks.Remove(existing);
            }
        }

        public IEnumerable<TaskModel> GetAllTasks()
        {
            return _tasks;
        }

        public TaskModel GetTask(int id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        public void UpdateTask(TaskModel task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));

            var existing = _tasks.FirstOrDefault(t => t.Id == task.Id);
            if (existing != null)
            {
                existing.Title = task.Title ?? existing.Title;
                existing.Description = task.Description ?? existing.Description;
                existing.IsCompleted = task.IsCompleted;
            }
        }

        public void MarkAsCompleted(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.IsCompleted = true;
            }
        }

    }
}
