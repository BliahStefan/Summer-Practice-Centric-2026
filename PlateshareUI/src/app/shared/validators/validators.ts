import { AbstractControl, ValidationErrors, ValidatorFn } from "@angular/forms";

// Custom validator used by the user form password field.
// Angular passes the current form control into this function every time the value changes.
export function PasswordValidation(control: AbstractControl): ValidationErrors | null {
    const value: string = control.value;

    const errors : ValidationErrors = {};
    
    if(!/[A-Z]/.test(value))
        errors['missingUppercase'] = true;
    if(!/[a-z]/.test(value))
        errors['missingLowercase'] = true;
    if(!/[0-9]/.test(value))
        errors['missingNumber'] = true;
    if(!/[!@#$%^&*,.?":|]/.test(value))
        errors['missingSpecialChar'] = true;
    
    return Object.keys(errors).length > 0 ? errors : null;
}

export const confirmPasswordValidation : ValidatorFn = (control: AbstractControl): ValidationErrors | null => {
  const password = control.get('password');
  const confirmPassword = control.get('confirmPassword');

  if(password && confirmPassword && password.value !== confirmPassword.value)
    return { confirmPassword: {message: 'Password and confirm password field must be the same.'} }
  return null;
};




export function minMinutes(min: number, label: string): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    if (value === null || value === undefined || value === '') return null;

    return Number(value) < min
      ? { minMinutes: { message: `${label} must be at least ${min} minutes.` } }
      : null;
  };
}


export function minServings(minNrServings: number, label: string): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    if (value === null || value === undefined || value === '') return null;
``
    return Number(value) < minNrServings
      ? { minServings: { message: `${label} must be at least ${1}.` } }
      : null;
  };
}


export function minLengthValidator(minLength: number, label: string): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    if (value === null || value === undefined || value === '') return null;

    const trimmed = String(value).trim();

    return trimmed.length < minLength
      ? { minLength: { message: `${label} must be at least ${minLength} characters long.` } }
      : null;
  };
}

export function maxLengthValidator(maxLength: number, label: string): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    if (value === null || value === undefined || value === '') return null;

    const trimmed = String(value).trim();

    return trimmed.length > maxLength
      ? { maxLength: { message: `${label} cannot exceed ${maxLength} characters.` } }
      : null;
  };
}

export function mustSelectOption(label: string): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    return (!value || value === '')
      ? { mustSelectOption: { message: `Please select a ${label}.` } }
      : null;
  };
}



export function imageValidator(control: AbstractControl): ValidationErrors | null {
  const file: File | null = control.value;

  if (!file) {
    return null; 
  }

  const allowedTypes = ['image/png', 'image/jpeg', 'image/jpg', 'image/webp'];
  if (!allowedTypes.includes(file.type)) {
    return { imageType: true };
  }

  const sizeMB = file.size / (1024 * 1024);
  if (sizeMB > 5) {
    return { imageSize: true };
  }

  return null;
}


