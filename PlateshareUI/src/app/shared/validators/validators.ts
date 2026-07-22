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




// Custom validator used by the user form email field.
// Angular passes the current form control into this function every time the value changes.
export function mustContainCentricDomain(control: AbstractControl): ValidationErrors | null {
    const value: string = control.value;

    // Returning null means the control is valid.
    if (value.includes('@centric.eu')){
        return null;
    }

    // Returning an object means the control is invalid.
    // The key can be checked in the template with errors?.['mustContainCentricDomain'].
    return {
        mustContainCentricDomain: true
    };
}

// Custom validator used by the product form category field.
// It requires the text to contain the word "electronics".
export function mustContainElectronicsInName(control: AbstractControl): ValidationErrors | null {
    const value: string = control.value;

    // Returning null means the validation passed.
    if (value.includes('electronics')){
        return null;
    }

    return {
        mustContainElectronicsInName: true
    };
}

export function minMinutes(min: number, label: string): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    if (value === null || value === undefined || value === '') return null;

    return Number(value) < min
      ? { minMinutes: { message: `${label} must be at least ${min} minutes.` } }
      : null;
  };
}


export function minServings(label: string): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    if (value === null || value === undefined || value === '') return null;

    return Number(value) <= 0
      ? { minServings: { message: `${label} must be at least ${1}.` } }
      : null;
  };
}

export function minIngredients(label: string): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    if (value === null || value === undefined || value === '') return null;
    return Number(value) <= 0
      ? { minIngredients: { message: `${label} must be at least ${1}.` } }
      : null;
  };
}   

export function minQty(label: string): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    if (value === null || value === undefined || value === '') return null;
    return Number(value) <= 0
      ? { minQty: { message: `${label} must be at least ${1}.` } }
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


