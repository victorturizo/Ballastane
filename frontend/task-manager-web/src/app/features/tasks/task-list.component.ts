import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { TaskService } from '../../core/services/task.service';
import { CreateTaskRequest, TaskItem, TaskState, TaskStateLabels } from '../../core/models/task.model';
import { TaskFormComponent } from './task-form.component';

type Editor = { open: boolean; task: TaskItem | null };

@Component({
  selector: 'app-task-list',
  imports: [DatePipe, TaskFormComponent],
  templateUrl: './task-list.component.html',
  styleUrl: './task-list.component.scss'
})
export class TaskListComponent implements OnInit {
  private readonly taskService = inject(TaskService);

  readonly tasks = signal<TaskItem[]>([]);
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly error = signal<string | null>(null);
  readonly editor = signal<Editor>({ open: false, task: null });

  readonly isEmpty = computed(() => !this.loading() && this.tasks().length === 0);

  readonly labels = TaskStateLabels;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);

    this.taskService.getAll().subscribe({
      next: tasks => {
        this.tasks.set(tasks);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load tasks. Please try again.');
        this.loading.set(false);
      }
    });
  }

  openCreate(): void {
    this.editor.set({ open: true, task: null });
  }

  openEdit(task: TaskItem): void {
    this.editor.set({ open: true, task });
  }

  closeEditor(): void {
    this.editor.set({ open: false, task: null });
  }

  statusClass(status: TaskState): string {
    return {
      [TaskState.Todo]: 'badge badge--todo',
      [TaskState.InProgress]: 'badge badge--progress',
      [TaskState.Done]: 'badge badge--done'
    }[status];
  }

  handleSave(request: CreateTaskRequest): void {
    const current = this.editor().task;
    this.saving.set(true);

    const request$ = current
      ? this.taskService.update(current.id, request)
      : this.taskService.create(request);

    request$.subscribe({
      next: saved => {
        // Replace in place when editing, prepend when creating, keeping the list reactive.
        this.tasks.update(list =>
          current ? list.map(t => (t.id === saved.id ? saved : t)) : [saved, ...list]
        );
        this.saving.set(false);
        this.closeEditor();
      },
      error: () => {
        this.error.set('Could not save the task. Please check the form and try again.');
        this.saving.set(false);
      }
    });
  }

  delete(task: TaskItem): void {
    if (!confirm(`Delete "${task.title}"? This cannot be undone.`)) {
      return;
    }

    this.taskService.delete(task.id).subscribe({
      next: () => this.tasks.update(list => list.filter(t => t.id !== task.id)),
      error: (err: HttpErrorResponse) => {
        this.error.set(err.status === 404 ? 'That task no longer exists.' : 'Could not delete the task.');
      }
    });
  }
}
