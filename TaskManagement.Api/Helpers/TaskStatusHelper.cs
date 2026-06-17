using TaskManagement.Data;

namespace TaskManagement.Api.Helpers
{
    public static class TaskStatusHelper
    {
        public static string ComputeTaskStatus(List<TaskItemStatus> taskItemStatuses)
        {
            if (taskItemStatuses == null || taskItemStatuses.Count == 0)
                return "Empty";

            bool allNew = taskItemStatuses.All(s => s == TaskItemStatus.New);
            if (allNew)
                return "New";

            bool allDone = taskItemStatuses.All(s => s == TaskItemStatus.Done);
            if (allDone)
                return "Done";

            bool hasInProgress = taskItemStatuses.Any(s => s == TaskItemStatus.InProgress);
            if (hasInProgress)
                return "InProgress";

            return "New";
        }
    }
}
