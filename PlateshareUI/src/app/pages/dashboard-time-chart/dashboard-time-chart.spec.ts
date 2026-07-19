import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DashboardTimeChart } from './dashboard-time-chart';

describe('DashboardTimeChart', () => {
  let component: DashboardTimeChart;
  let fixture: ComponentFixture<DashboardTimeChart>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardTimeChart],
    }).compileComponents();

    fixture = TestBed.createComponent(DashboardTimeChart);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
