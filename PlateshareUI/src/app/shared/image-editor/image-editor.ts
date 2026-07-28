import { Component, signal } from '@angular/core';
import { NgClass } from '@angular/common';
import { PhotoService } from '../../services/photo.service';
import { ImageCropperComponent, ImageCroppedEvent, LoadedImage } from 'ngx-image-cropper';

@Component({
  selector: 'app-image-editor',
  imports: [ImageCropperComponent, NgClass],
  templateUrl: './image-editor.html',
  styleUrl: './image-editor.scss',
})
export class ImageEditor {

  public imagePreview = signal<string | null>(null);
  protected imageFile: File | null = null;
  protected isDragging = false;
  protected isSubmitting = false;

  protected imageError: string | null = null;
  protected confirmError = signal<string | null>(null);
  private readonly allowedImageTypes = ['image/png', 'image/jpeg', 'image/jpg'];
  private readonly maxImageSizeMB = 5;

  protected imageChangedEvent: Event | null = null;
  protected showCropper = false;
  protected rotation = 0;
  protected scale = 1;
  protected transform = {};
  private croppedBlob: Blob | null = null;

  private finishedUploading = false;

  constructor(
    private readonly photoService: PhotoService
  ) {}

  private validateImage(file: File): boolean {
    this.imageError = null;

    if (!this.allowedImageTypes.includes(file.type)) {
      this.imageError = 'Invalid format. Only PNG, JPG or WEBP allowed.';
      return false;
    }

    const sizeMB = file.size / (1024 * 1024);
    if (sizeMB > this.maxImageSizeMB) {
      this.imageError = `Image too large (${sizeMB.toFixed(1)}MB). Max ${this.maxImageSizeMB}MB.`;
      return false;
    }

    return true;
  }

  onImageSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) return;
    if (!this.validateImage(file)) {
      return;
    }
    this.imageChangedEvent = event;
    this.showCropper = true;
    this.finishedUploading = false;
    this.confirmError.set(null);
    this.rotation = 0;
    this.scale = 1;
    this.transform = {};
  }

  onDragOver(event: DragEvent): void {
    event.preventDefault();
    this.isDragging = true;
  }

  onDragLeave(): void {
    this.isDragging = false;
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    this.isDragging = false;
    const file = event.dataTransfer?.files?.[0];
    if (!file) return;
    if (!this.validateImage(file)) {
      return;
    }
    const dataTransfer = new DataTransfer();
    dataTransfer.items.add(file);
    const input = document.createElement('input');
    input.type = 'file';
    input.files = dataTransfer.files;
    const fakeEvent = { target: input } as unknown as Event;

    this.imageChangedEvent = fakeEvent;
    this.showCropper = true;
    this.finishedUploading = false;
    this.confirmError.set(null);
    this.rotation = 0;
    this.scale = 1;
    this.transform = {};
  }

  imageCropped(event: ImageCroppedEvent): void {
    this.croppedBlob = event.blob ?? null;
    if (event.objectUrl) {
      this.imagePreview.set(event.objectUrl);
    } else if (event.base64) {
      this.imagePreview.set(event.base64);
    }
  }

  imageLoaded(_image: LoadedImage): void {
  }

  loadImageFailed(): void {
    console.warn('Failed to load image.');
    this.showCropper = false;
  }

  rotateLeft(): void {
    this.rotation -= 15;
    this.updateTransform();
  }

  rotateRight(): void {
    this.rotation += 15;
    this.updateTransform();
  }

  zoomIn(): void {
    this.scale += 0.1;
    this.updateTransform();
  }

  zoomOut(): void {
    this.scale = Math.max(0.1, this.scale - 0.1);
    this.updateTransform();
  }

  private updateTransform(): void {
    this.transform = {
      rotate: this.rotation,
      scale: this.scale
    };
  }

  confirmCrop(): void {
    if (this.croppedBlob) {
      this.imageFile = new File([this.croppedBlob], 'recipe-image.png', { type: this.croppedBlob.type || 'image/png' });
    }
    this.showCropper = false;
    this.finishedUploading = true;
    this.confirmError.set(null);
  }

  cancelCrop(): void {
    this.showCropper = false;
    this.imageChangedEvent = null;
    this.imagePreview.set(null);
    this.imageFile = null;
    this.croppedBlob = null;
    this.imageError = null;
    this.finishedUploading = false;
    this.confirmError.set(null);
  }

  public uploadPhoto(recipeId: string) {
    if (!this.imageFile) {
      this.imageError = 'Please add a recipe photo.';
      return;
    }

    return this.photoService.uploadPhoto(this.imageFile, recipeId);
  }

  public isImageLoaded(): boolean {
    return this.finishedUploading;
  }

  public hasImage(): boolean {
    return this.imagePreview() !== null;
  }

  public flagNotConfirmed(): void {
    this.confirmError.set('You must confirm your photo by clicking Apply');
  }

  public flagNoImage(): void {
    this.confirmError.set('Please add a recipe photo');
  }
}