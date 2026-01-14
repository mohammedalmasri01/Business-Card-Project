import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common'; 
import { BusinessCardService } from '../../services/business-card.service';
import { BusinessCard } from '../../models/models';

@Component({
  selector: 'app-business-card-list',
  standalone: false,
 
  templateUrl: './business-card-list.component.html',
  styleUrls: ['./business-card-list.component.scss']
})
export class BusinessCardListComponent implements OnInit {
  cards: BusinessCard[] = [];

  constructor(private svc: BusinessCardService) { }

  ngOnInit(): void {
    this.load();
  }

  load() {
    this.svc.getAll().subscribe({
      next: (res) => this.cards = res,
      error: (err) => console.error(err)
    });
  }

 
  toDataUrl(base64?: string | null): string | null {
    if (!base64) return null;
    return `data:image/jpeg;base64,${base64}`;
  }
}
