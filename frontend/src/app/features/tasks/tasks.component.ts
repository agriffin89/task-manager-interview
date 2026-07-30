import { Component, inject, OnInit } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { Router } from "@angular/router";
import { AuthService } from "../../core/auth.service";
import { TaskService } from "../../core/task.service";
import { TaskInput, TaskItem, TaskStatus } from "../../core/models";

@Component({
  standalone: true,
  imports: [FormsModule],
  selector: "app-tasks",
  templateUrl: "./tasks.component.html",
})
export class TasksComponent implements OnInit {
  tasks: TaskItem[] = [];
  loading = true;
  error = "";
  editingId: number | null = null;
  private service = inject(TaskService);
  private auth = inject(AuthService);
  private router = inject(Router);
  form: TaskInput = {
    title: "",
    description: "",
    status: 0,
    dueDate: new Date().toISOString().slice(0, 10),
  };

  ngOnInit() {
    this.load();
  }

  load() {
    this.loading = true;
    this.service.getAll().subscribe({
      next: (r) => {
        this.tasks = r;
        this.loading = false;
      },
      error: () => {
        this.error = "Unable to load tasks.";
        this.loading = false;
      },
    });
  }

  save() {
    this.error = "";
    const call = this.editingId
      ? this.service.update(this.editingId, this.form)
      : this.service.create(this.form);
    call.subscribe({
      next: () => {
        this.reset();
        this.load();
      },
      error: (e) => (this.error = e.error?.message ?? "Unable to save task."),
    });
  }

  edit(task: TaskItem) {
    this.editingId = task.id;
    this.form = {
      title: task.title,
      description: task.description ?? "",
      status: task.status,
      dueDate: task.dueDate,
    };
  }

  remove(id: number) {
    if (confirm("Delete this task?"))
      this.service.delete(id).subscribe(() => this.load());
  }

  reset() {
    this.editingId = null;
    this.form = {
      title: "",
      description: "",
      status: 0,
      dueDate: new Date().toISOString().slice(0, 10),
    };
  }

  logout() {
    this.auth.logout();
    this.router.navigate(["/login"]);
  }

  statusLabel(status: TaskStatus) {
    return ["Pending", "In progress", "Completed"][status];
  }
}
