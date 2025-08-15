import { Component, signal, OnInit } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterOutlet } from '@angular/router';
import { CelebrityService } from '../../Services/celebrity-service';
import { Celebrity } from '../../Models/celebrity';
import { CelebrityUpdateRequest } from '../../Models/celebrity-update-request';
import { ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-celebrities',
  standalone: true,
  imports: [RouterOutlet, CommonModule, FormsModule],
  providers: [DatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './celebrities.html',
  styleUrl: './celebrities.css'
})
export class Celebrities implements OnInit {
  celebrities: Celebrity[] = [];
  loading = false;
  error = '';
  editingError = '';
  editingCelebrity: Celebrity | null = null;
  editedFormData: CelebrityUpdateRequest = {
    name: '',
    birthDate: '',
    gender: '',
    role: '',
    imageUrl: '',
  };
  saving = false;
  showConfirmation = false;
  celebrityToDelete: { id: string; name: string } | null = null;

  constructor(
    private celebrityService: CelebrityService, 
    private changeDetector: ChangeDetectorRef, 
    private datePipe: DatePipe) {}

  protected readonly title = signal('celebrity-app-UI');

  ngOnInit(): void {
    this.GetAllCelebrities();
  }

  trackByCelebrity(index: number, celebrity: Celebrity): string {
    return celebrity.id;
  }

  GetAllCelebrities(): void {
    this.loading = true;
    this.error = '';
    
    this.celebrityService.getCelebrities().subscribe({
      next: (celebrities) => {
         celebrities = celebrities.map(celeb => {
            return {...celeb, birthDate: this.datePipe.transform(celeb.birthDate, 'dd.MM.yyyy') || ''};
        }); 

        this.celebrities = celebrities;
        this.loading = false;
        this.changeDetector.markForCheck();
        console.log('Celebrities sre set', this.celebrities)
      },
      error: (error) => {
        console.error('Error loading celebrities:', error);
        this.error = 'Failed to load celebrities. Please try again.';
        this.loading = false;
        this.changeDetector.markForCheck();
      }
    });
  }

  editCelebrity(celebrity: Celebrity): void {
    console.log(celebrity)
    this.editingCelebrity = celebrity;
    this.editedFormData = {
      name: celebrity.name,
      birthDate: celebrity.birthDate,
      gender: celebrity.gender,
      role: celebrity.role,
      imageUrl: celebrity.imageUrl
    };
    this.editingError = '';
  }

  closeModal(event?: Event): void {
    if (event) {
      event.preventDefault();
    }
    this.editingCelebrity = null;
    this.editedFormData = {
      name: '',
      birthDate: '',
      gender: '',
      role: '',
      imageUrl: ''
    };
  }

  saveChanges(): void {
    if (!this.editingCelebrity) return;

    this.saving = true;

    const birthDateObj = this.parseDateString(this.editedFormData.birthDate || '');

    const dataToUpdate = {
      ...this.editedFormData,
      birthDate: birthDateObj ? this.datePipe.transform(birthDateObj, 'dd.MM.yyyy') || '' : ''
    };

    this.celebrityService.updateCelebrity(this.editingCelebrity.id, dataToUpdate).subscribe({
      next: (updatedCeleb) => {
        updatedCeleb.birthDate = this.datePipe.transform(birthDateObj, 'dd.MM.yyyy') || ''

        const index = this.celebrities.findIndex(c => c.id === this.editingCelebrity!.id);
        if (index !== -1) {
          this.celebrities[index] = { ...this.celebrities[index], ...updatedCeleb };
        }
        this.closeModal();
        this.error = ''
        this.saving = false;
        this.changeDetector.markForCheck();
      },
      error: (error) => {
        console.error('Error updating celebrity:', error.error);

        this.editingError = Array.isArray(error?.error)
          ? error.error.map((e: any) => e.errorMessage).join(' ')
          : 'Failed to update celebrity. Please try again.';

        this.changeDetector.markForCheck();
        this.saving = false
      }
    });
  }

  deleteCelebrity(id: string, name: string): void {
    this.celebrityToDelete = { id, name };
    this.showConfirmation = true;
    this.changeDetector.markForCheck();
  }

  closeConfirmation(): void {
    this.showConfirmation = false;
    this.celebrityToDelete = null;
  }

  confirmDelete(): void {
    if (!this.celebrityToDelete) return;

    this.celebrityService.deleteCelebrity(this.celebrityToDelete.id).subscribe({
      next: () => {
        this.celebrities = this.celebrities.filter(c => c.id !== this.celebrityToDelete!.id);
        this.closeConfirmation();
        this.error = '';
        this.changeDetector.markForCheck();
      },
      error: (error) => {
        console.error('Error deleting celebrity:', error);
        this.error = 'Failed to delete celebrity. Please try again.';
        this.closeConfirmation();
        this.changeDetector.markForCheck();
      }
    });
  }

  resetData(): void {
    if (!confirm('Are you sure you want to reset all data to the original state?')) {
      return;
    }

    this.loading = true;
    this.celebrityService.resetData().subscribe({
      next: () => {
        this.GetAllCelebrities();
      },
      error: (error) => {
        console.error('Error resetting data:', error);
        this.error = 'Failed to reset data. Please try again.';
        this.loading = false;
      }
    });
  }

  onImageError(event: any): void {
    event.target.src = 'assets/placeholder.jpg';
  }

  parseDateString(dateStr: string): Date | null {
    if (!dateStr) return null;
    const parts = dateStr.split('.');
    if (parts.length !== 3) return null;
    const day = parseInt(parts[0], 10);
    const month = parseInt(parts[1], 10) - 1;
    const year = parseInt(parts[2], 10);
    return new Date(year, month, day);
  }
}
