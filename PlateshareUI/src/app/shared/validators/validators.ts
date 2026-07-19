import { AbstractControl, ValidationErrors } from "@angular/forms";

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
