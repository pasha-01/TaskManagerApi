namespace TaskManagerApi.Contracts
{
    public interface ITaskRepository
    {
        List<Models.TaskModel> GetTasksByUserId(int userId);
        void CreateTask(Models.TaskModel task);
        void UpdateTask(Models.TaskModel task);
        void DeleteTask(int taskId);
    }

}
