import { Component, inject } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { Router } from "@angular/router";
import { AuthService } from "../../core/auth.service";

@Component({
  standalone: true,
  imports: [FormsModule],
  selector: "app-login",
  templateUrl: "./login.component.html",
})
export class LoginComponent {
  username = "demo";
  password = "Demo123!";
  registerMode = false;
  loading = false;
  error = "";
  private auth = inject(AuthService);
  private router = inject(Router);

  submit() {
    this.error = "";
    this.loading = true;
    const call = this.registerMode
      ? this.auth.register(this.username, this.password)
      : this.auth.login(this.username, this.password);
    call.subscribe({
      next: () => this.router.navigate(["/tasks"]),
      error: (e) => {
        this.error = e.error?.message ?? "Unable to continue.";
        this.loading = false;
      },
    });
  }
}
