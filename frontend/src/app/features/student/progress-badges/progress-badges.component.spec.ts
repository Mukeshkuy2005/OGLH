import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ProgressBadgesComponent } from './progress-badges.component';

describe('ProgressBadgesComponent', () => {
  let component: ProgressBadgesComponent;
  let fixture: ComponentFixture<ProgressBadgesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProgressBadgesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ProgressBadgesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
