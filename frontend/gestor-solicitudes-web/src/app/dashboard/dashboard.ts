import { Component, inject, OnInit } from '@angular/core';
import { DashboardService } from '../core/services/dashboard.service';
import { DashboardResumen } from '../core/models/dashboard.model';

@Component({
  selector: 'app-dashboard',
  imports: [],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class Dashboard implements OnInit {
  private dashboardService = inject(DashboardService);

  resumen?: DashboardResumen;

  ngOnInit(): void {
    this.loadResumen();
  }

  loadResumen(): void {
    this.dashboardService.getResumen()
      .subscribe({
        next: response => {
          this.resumen = response;
        }
      });
  }
}