using TaskManager.Models;

namespace TaskManager.Services
{
    public class TaskService
    {
        private static List<TaskItem> _tasks = new();
        private static int _nextId = 1;

        public List<TaskItem> GetAll(string? search, string? prio, bool? status)
        {
            var query = _tasks.AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x=>x.Title.Contains(search, StringComparison.OrdinalIgnoreCase));
            }
            if (!string.IsNullOrEmpty(prio))
            {
                query = query.Where(x => x.Priority.Equals(prio, StringComparison.OrdinalIgnoreCase));
            }

            if (status.HasValue)
            {
                query = query.Where(x => x.IsCompleted == status.Value);
            }

            return query.ToList();
        }

        public TaskItem? GetById(int id) =>
            _tasks.FirstOrDefault(t => t.Id == id);

        public TaskItem Create(TaskItem task)
        {
            task.Id = _nextId++;
            _tasks.Add(task);
            return task;
        }

        public bool Update(int id, TaskItem updatedTask)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return false;

            task.Title = updatedTask.Title;
            task.Description = updatedTask.Description;
            task.Deadline = updatedTask.Deadline;
            task.Priority = updatedTask.Priority;
            task.IsCompleted = updatedTask.IsCompleted;
            return true;
        }

        public bool Delete(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return false;
            _tasks.Remove(task);
            return true;
        }
        public bool ChangeStatus(int id, bool status)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return false;
            task.IsCompleted = status;
            return true;
        }
        public bool ChangeListStatus(List<changeListStatus> model)
        {
            foreach (var item in model)
            {
                var task = _tasks.FirstOrDefault(t => t.Id == item.id);
                if (task == null) return false;
                task.IsCompleted = item.status;
            }
            return true;
        }
    }
}
