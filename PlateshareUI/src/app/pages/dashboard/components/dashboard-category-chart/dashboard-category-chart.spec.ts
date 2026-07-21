import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DashboardCategoryChart } from './dashboard-category-chart';

describe('DashboardCategoryChart', () => {
  let component: DashboardCategoryChart;
  let fixture: ComponentFixture<DashboardCategoryChart>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardCategoryChart],
    }).compileComponents();

    fixture = TestBed.createComponent(DashboardCategoryChart);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
