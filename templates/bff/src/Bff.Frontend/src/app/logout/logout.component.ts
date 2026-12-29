import {Component, DestroyRef, inject, input, Input, OnInit, output, signal} from '@angular/core';
import {FormControl, FormGroup, ReactiveFormsModule, Validators} from '@angular/forms';
import {ActivatedRoute, Router} from '@angular/router';
import {AuthService} from '@services/auth/auth.service';
import {takeUntilDestroyed} from '@angular/core/rxjs-interop';

@Component({
  selector: 'app-logout',
  imports: [ReactiveFormsModule],
  templateUrl: './logout.component.html',
  styleUrl: './logout.component.html'
})
export class LogoutComponent implements OnInit {
    ngOnInit(): void {

    }
}
