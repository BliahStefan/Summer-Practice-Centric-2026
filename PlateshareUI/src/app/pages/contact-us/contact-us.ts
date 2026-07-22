import { Component } from '@angular/core';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';

@Component({
  selector: 'app-contact-us',
  imports: [],
  templateUrl: './contact-us.html',
  styleUrl: './contact-us.scss',
})
export class ContactUs {
    protected readonly formUrl: SafeResourceUrl;
 
  constructor(private readonly sanitizer: DomSanitizer) {
    this.formUrl = this.sanitizer.bypassSecurityTrustResourceUrl(
      'https://docs.google.com/forms/d/e/1FAIpQLScpPwO97NZKG_9bgwT-1_s6frjAcKmq6ZTn4CperuWJn0PRGg/viewform?embedded=true'
    );
  }
}
