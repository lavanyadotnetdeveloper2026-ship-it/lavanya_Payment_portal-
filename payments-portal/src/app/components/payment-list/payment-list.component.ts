import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { PaymentService, Payment } from '../../services/payment.service';

@Component({
  selector: 'app-payment-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './payment-list.component.html',
  styleUrls: ['./payment-list.component.scss']
})
export class PaymentListComponent implements OnInit {
  payments: Payment[] = [];
  loading = false;
  error = '';

  constructor(private paymentService: PaymentService, private router: Router) {}

  ngOnInit(): void {
    this.loadPayments();
  }

  loadPayments(): void {
    this.loading = true;
    this.error = '';
    this.paymentService.getAll().subscribe({
      next: (data) => { this.payments = data; this.loading = false; },
      error: () => { this.error = 'Failed to load payments.'; this.loading = false; }
    });
  }

  addPayment(): void {
    this.router.navigate(['/payments/new']);
  }

  editPayment(id: number): void {
    this.router.navigate(['/payments/edit', id]);
  }

  deletePayment(id: number, ref: string): void {
    if (!confirm(`Delete payment ${ref}?`)) return;
    this.paymentService.delete(id).subscribe({
      next: () => this.loadPayments(),
      error: () => { this.error = 'Failed to delete payment.'; }
    });
  }
}
