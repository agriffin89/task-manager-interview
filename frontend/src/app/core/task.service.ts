import { Injectable, inject } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { TaskInput, TaskItem } from "./models";

@Injectable({ providedIn: "root" })
export class TaskService {
  private http = inject(HttpClient);
  private api = "http://localhost:5050/api/tasks";
  getAll() {
    return this.http.get<TaskItem[]>(this.api);
  }
  create(task: TaskInput) {
    return this.http.post<TaskItem>(this.api, task);
  }
  update(id: number, task: TaskInput) {
    return this.http.put<TaskItem>(`${this.api}/${id}`, task);
  }
  delete(id: number) {
    return this.http.delete<void>(`${this.api}/${id}`);
  }
}
