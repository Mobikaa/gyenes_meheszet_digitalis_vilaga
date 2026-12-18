import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { OrderConfirmationService } from '../../services/order/order-confirmation.service';

@Component({
  selector: 'app-thankyou',
  imports: [],
  templateUrl: './thankyou.html',
  styleUrl: './thankyou.scss',
})
export class Thankyou {
  private router = inject(Router);
  private orderConfirmationService = inject(OrderConfirmationService);

  orderId: number | null = null;

  constructor() {
    this.orderId = this.orderConfirmationService.consumeOrderId();

    if (!this.orderId) {
      this.router.navigate(['/home']);
    }
  }
}
