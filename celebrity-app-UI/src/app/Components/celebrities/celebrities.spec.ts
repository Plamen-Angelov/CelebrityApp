import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Celebrities } from './celebrities';

describe('Celebrities', () => {
  let component: Celebrities;
  let fixture: ComponentFixture<Celebrities>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Celebrities]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Celebrities);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
