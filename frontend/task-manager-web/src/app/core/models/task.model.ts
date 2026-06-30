export enum TaskState {
  Todo = 0,
  InProgress = 1,
  Done = 2
}

export const TaskStateLabels: Record<TaskState, string> = {
  [TaskState.Todo]: 'To Do',
  [TaskState.InProgress]: 'In Progress',
  [TaskState.Done]: 'Done'
};

export interface TaskItem {
  id: string;
  title: string;
  description: string | null;
  status: TaskState;
  dueDateUtc: string | null;
  createdAtUtc: string;
  updatedAtUtc: string | null;
}

export interface CreateTaskRequest {
  title: string;
  description: string | null;
  status: TaskState;
  dueDateUtc: string | null;
}

export type UpdateTaskRequest = CreateTaskRequest;
