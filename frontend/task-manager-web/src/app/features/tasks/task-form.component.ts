import { Component, computed, effect, inject, input, output } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CreateTaskRequest, TaskItem, TaskState, TaskStateLabels } from '../../core/models/task.model';

@Component({
  selector: 'app-task-form',
  imports: [ReactiveFormsModule],
  templateUrl: './task-form.component.html',
  styleUrl: './task-form.component.scss'
})
export class TaskFormComponent {
  private readonly fb = inject(FormBuilder);

  /** When provided the form acts as an editor; otherwise it creates a new task. */
  readonly task = input<TaskItem | null>(null);
  readonly submitting = input(false);

  readonly save = output<CreateTaskRequest>();
  readonly cancel = output<void>();

  readonly isEditing = computed(() => this.task() !== null);

  readonly states: { value: TaskState; label: string }[] = [
    { value: TaskState.Todo, label: TaskStateLabels[TaskState.Todo] },
    { value: TaskState.InProgress, label: TaskStateLabels[TaskState.InProgress] },
    { value: TaskState.Done, label: TaskStateLabels[TaskState.Done] }
  ];

  readonly form = this.fb.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(200)]],
    description: ['', [Validators.maxLength(2000)]],
    status: [TaskState.Todo, [Validators.required]],
    dueDate: ['']
  });

  constructor() {
    // Re-seed the form whenever the task being edited changes.
    effect(() => {
      const current = this.task();
      if (current) {
        this.form.setValue({
          title: current.title,
          description: current.description ?? '',
          status: current.status,
          dueDate: current.dueDateUtc ? current.dueDateUtc.substring(0, 10) : ''
        });
      } else {
        this.form.reset({ title: '', description: '', status: TaskState.Todo, dueDate: '' });
      }
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const raw = this.form.getRawValue();
    this.save.emit({
      title: raw.title.trim(),
      description: raw.description.trim() ? raw.description.trim() : null,
      status: Number(raw.status) as TaskState,
      // Send a full ISO timestamp (UTC midnight) so the API binds it as DateTime.
      dueDateUtc: raw.dueDate ? new Date(`${raw.dueDate}T00:00:00.000Z`).toISOString() : null
    });
  }
}
