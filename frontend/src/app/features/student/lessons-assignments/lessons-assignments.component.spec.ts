import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LessonsAssignmentsComponent } from './lessons-assignments.component';

describe('LessonsAssignmentsComponent', () => {
  let component: LessonsAssignmentsComponent;
  let fixture: ComponentFixture<LessonsAssignmentsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LessonsAssignmentsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(LessonsAssignmentsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
