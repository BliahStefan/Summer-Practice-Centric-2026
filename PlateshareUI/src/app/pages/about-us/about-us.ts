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
      initials: 'CF',
      role: 'Full-Stack Developer',
      bio: 'Calin is a passionate full stack developer with expertise in Angular and .NET. He enjoys building scalable web applications and exploring new technologies.',
      color: '#C0522A'
    },
    {
      name: 'Valentin Mînzu',
      initials: 'VM',
      role: 'Full-Stack Developer',
      bio: 'Valentin is a skilled full stack developer with experience in Angular and .NET. He is dedicated to creating efficient and user-friendly applications.',
      color: '#F0A060'
    },
    {
      name: 'Ștefan-Matei Bliah',
      initials: 'SB',
      role: 'Full-Stack Developer',
      bio: 'Stefan is a talented full stack developer with a strong background in Angular and .NET. He is passionate about delivering high-quality software solutions.',
      color: '#6B8F71'
    },
    {
      name: 'Theodor-Alexandru Talmaciu',
      initials: 'TT',
      role: 'Full-Stack Developer',
      bio: 'Theodor is a dedicated full stack developer with expertise in Angular and .NET. He enjoys working on challenging projects and continuously improving his skills.',
      color: '#7C6D9E'
    },
    {
      name: 'Bogdan Mihăieș',
      initials: 'BM',
      role: 'Full-Stack Developer',
      bio: 'Bogdan is a skilled full stack developer with experience in Angular and .NET. He is committed to delivering innovative solutions and contributing to the success of the team.',
      color: '#7C6D9E'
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
