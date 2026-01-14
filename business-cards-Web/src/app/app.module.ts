import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { RouterModule, Routes } from '@angular/router';


import { AppComponent } from './app.component';
import { BusinessCardFormComponent } from './components/business-card-form/business-card-form.component';
import { BusinessCardListComponent } from './components/business-card-list/business-card-list.component';
import { AppRoutingModule } from './app-routing.module';
const routes: Routes = [
  { path: '', redirectTo: 'list', pathMatch: 'full' },
  { path: 'list', component: BusinessCardListComponent },
  { path: 'add', component: BusinessCardFormComponent },
  
  { path: '**', redirectTo: 'list' }
];

@NgModule({
  declarations: [
    AppComponent,
    BusinessCardFormComponent,
    BusinessCardListComponent
  ],
  imports: [
    BrowserModule,
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    HttpClientModule,
    RouterModule.forRoot(routes),
    AppRoutingModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
