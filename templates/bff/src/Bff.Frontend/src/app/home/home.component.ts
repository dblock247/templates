import {Component, DestroyRef, inject, input, Input, OnInit, output, signal} from '@angular/core';
import {FormControl, FormGroup, ReactiveFormsModule, Validators} from '@angular/forms';
import {ActivatedRoute, Router} from '@angular/router';
import {AuthService} from '@services/auth/auth.service';
import {takeUntilDestroyed} from '@angular/core/rxjs-interop';

@Component({
  selector: 'app-home',
  imports: [ReactiveFormsModule],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss'
})
export class HomeComponent implements OnInit {
  @Input({ required: true }) title!: string;
  @Input({ required: true }) description!: string;

  destroyRef = inject(DestroyRef);
  private activatedRoute = inject(ActivatedRoute);
  private router = inject(Router);
  // private authSvc = inject(AuthService)


  total = input.required<number>();
  close = output<number>();
  test = signal<number>(9)

  form = new FormGroup({
    email: new FormControl('', {
      validators: [Validators.email, Validators.required],
    }),
    password: new FormControl('', {
      validators: [Validators.required, Validators.minLength(6)],
    }),
  })

  ngOnInit() {
    // this.test.set(10);
    // this.close.emit(this.total());

    const subscription = this.activatedRoute.paramMap.subscribe({
      next: params => console.log(params),
      error: error => console.log(error),
      complete: () => console.log("completed"),
    })

    // this.authSvc.login()
    //   .pipe(takeUntilDestroyed(this.destroyRef))
    //   .subscribe({
    //     next: response => console.log(response),
    //     error: error => console.error(error),
    //     complete: () => console.log("Logged In.")
    //   });

    this.destroyRef.onDestroy(() => subscription.unsubscribe())
  }

  onSubmit = () => {
    console.log(this.form);
  }
}
