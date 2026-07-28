import { Routes } from '@angular/router';
import { NotFoundComponent } from './pages/not-found/not-found.component';
import { RecipesComponent } from './pages/recipes/recipes.component';
import { RecipeDetailsComponent } from './pages/recipe-details/recipe-details.component';
import { RecipeFormComponent } from './pages/recipe-form/recipe-form.component';
import { LoginComponent } from './pages/login/login.component';
import { RegisterComponent } from './pages/register/register.component';
import { authGuard } from './guards/auth.guard';
import { Dashboard } from './pages/dashboard/dashboard';
import { ContactUs } from './pages/contact-us/contact-us';
import { AboutUs } from './pages/about-us/about-us';
import { EditRecipe } from './pages/edit-recipe/edit-recipe';
import { Profile } from './pages/profile/profile';
import { ForgotPassword } from './pages/forgot-password/forgot-password';
import { ResetPassword } from './pages/reset-password/reset-password';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },

  {
    path:'dashboard',
    component:Dashboard
  },

  {
    path:'contact-us',
    component:ContactUs
  },

  {
    path:'about-us',
    component:AboutUs
  },

  // /login renders LoginComponent
  {
    path: 'login',
    component: LoginComponent
  },

  // /register renders RegisterComponent
  {
    path: 'register',
    component: RegisterComponent
  },

  // /Recipe-form renders RecipeFormComponent — protected by authGuard
  {
    path: 'recipe-form',
    component: RecipeFormComponent,
    canActivate: [authGuard]
  },

  // /Recipes renders RecipesComponent
  {
    path: 'recipes',
    component: RecipesComponent,
    canActivate:[authGuard]
  },
  {
    path: 'recipes/:id',
    component: RecipeDetailsComponent,
    canActivate:[authGuard]
  },

  {
    path:'edit-recipe/:id',
    component:EditRecipe,
    canActivate:[authGuard]
  },
  {
    path: 'profile',
    component: Profile,
    canActivate: [authGuard]
  },
  {
  path: 'profile/:username',
  component: Profile,
  canActivate: [authGuard]
  },

  {
  path: 'forgot-password',
  component: ForgotPassword
  },
  
  {
    path: 'reset-password',
    component: ResetPassword
  },

  // Any unknown path -> NotFoundComponent
  {
    path: '**',
    component: NotFoundComponent
  }
];
