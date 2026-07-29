import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
@Component({
  selector: 'app-about',
  imports: [CommonModule],
  templateUrl: './about-us.html',
  styleUrls: ['./about-us.scss']
})
export class AboutUs {

  team = [
    {
      name: 'Călin-Ștefan Fodor',
      image: 'Calin.jpeg',
      bio: 'Working on this project was a great opportunity to learn about the development of web apps and acquire skills in .NET and Angular. On the backend side I worked on the services that implemented the business logic of the app and on the frontend I made the dashboard for both the normal users and the admin and contributed to the recipe details page'
    },
    {
      name: 'Valentin Mînzu',
      image: 'Valentin.jpg',
      bio: 'For me, it was a great experience. I was able to learn new technologies used in a day-to-day employee’s work, such as .NET, Angular, and many other tools. I was paired with a wonderful team, which I am very thankful for, and together we built this web application called PlateShare. In this project, I implemented the backend controllers, the About Us and Recipe Details pages on the frontend, and the integration tests to make sure everything worked as expected.'
    },
    {
      name: 'Ștefan-Matei Bliah',
      image: 'Stefan.jpg',
      bio: 'Overall, this was a challenging and rewarding experience, in which I worked in a great environment alongside wonderful colleagues and gained valuable knowledge of .NET and Angular technologies. On the frontend, I developed the ddd new recipe form including the ingredient search feature, recipe searching with filtering and recipe cards, the user profile page, and the image editing functionality and embedded a Google Forms feedback form into the application. On the backend, I implemented the repository layer and defined the database entities and their relationships.'
    },
    {
      name: 'Theodor-Alexandru Talmaciu',
      image: 'Theodor.jpg',
      bio: 'It was a great experience building this application with my hardworking team. I improved my teamwork skills, gained some useful tips from our trainers and created new friendships (hopefully). My key contributions included authentication (including password reset flow), landing page, register page, donloading recipe information as PDF and local deployment of the project.'
    },
    {
      name: 'Bogdan Mihăeș',
      image: 'Bogdan.jpg',
      bio: 'I really enjoyed contributing on this project and I think I became a better developer at the end of this experience. I worked on the about us and edit recipe pages on the FE and implemented validations, middleware and unit tests on the backend side.'
    }
  ];

  techCards = [
    {
      label: 'Frontend',
      value: 'Angular + TypeScript'
    },
    {
      label: 'Styling',
      value: 'SCSS + Component styles'
    },
    {
      label: 'Backend',
      value: '.NET 8 Web API'
    },
    {
      label: 'Database',
      value: 'SQL Server'
    },
    {
      label: 'Storage',
      value: 'Entity Framework + file upload'
    },
    {
      label: 'Auth',
      value: 'JWT authentication'
    }
  ];
}
