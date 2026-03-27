import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { PaymentService, CreatePaymentRequest, UpdatePaymentRequest, Payment } from '../../services/payment.service';

@Component({
  selector: 'app-payment-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './payment-form.component.html',
  styleUrls: ['./payment-form.component.scss']
})
export class PaymentFormComponent implements OnInit {
  isEditMode = false;
  paymentId: number | null = null;
  existingPayment: Payment | null = null;

  amount: number | null = null;
  currency = 'USD';
  currencies = ['USD', 'EUR', 'INR', 'GBP'];

  loading = false;
  saving = false;
  error = '';
  success = '';

  constructor(
    private paymentService: PaymentService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode = true;
      this.paymentId = +id;
      this.loadPayment(this.paymentId);
    }
  }

  loadPayment(id: number): void {
    this.loading = true;
    this.paymentService.getAll().subscribe({
      next: (payments) => {
        const p = payments.find(x => x.id === id);
        if (p) {
          this.existingPayment = p;
          this.amount = p.amount;
          this.currency = p.currency;
        } else {
          this.error = 'Payment not found.';
        }
        this.loading = false;
      },
      error: () => { this.error = 'Failed to load payment.'; this.loading = false; }
    });
  }

  save(): void {
    if (!this.amount || this.amount <= 0) {
      this.error = 'Amount must be greater than 0.'; return;
    }
    this.error = '';
    this.saving = true;

    if (this.isEditMode && this.paymentId) {
      const req: UpdatePaymentRequest = { amount: this.amount, currency: this.currency };
      this.paymentService.update(this.paymentId, req).subscribe({
        next: () => { this.success = 'Payment updated!'; setTimeout(() => this.router.navigate(['/payments']), 1000); },
        error: (e) => { this.error = e.error?.error || 'Update failed.'; this.saving = false; }
      });
    } else {
      const req: CreatePaymentRequest = {
        clientRequestId: crypto.randomUUID(),
        amount: this.amount,
        currency: this.currency
      };
      this.paymentService.create(req).subscribe({
        next: (p) => { this.success = `Payment ${p.reference} created!`; setTimeout(() => this.router.navigate(['/payments']), 1000); },
        error: (e) => { this.error = e.error?.error || 'Create failed.'; this.saving = false; }
      });
    }
  }

  cancel(): void {
    this.router.navigate(['/payments']);
  }
}
