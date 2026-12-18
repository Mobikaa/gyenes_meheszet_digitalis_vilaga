import { Injectable } from '@angular/core';
import { CanActivate, Router } from '@angular/router';
import { OrderConfirmationService } from '../services/order/order-confirmation.service';

@Injectable({
  providedIn: 'root'
})
export class ThankyouGuard implements CanActivate {
  constructor(
    private router: Router,
    private orderConfirmationService: OrderConfirmationService
  ) {}

  canActivate(): boolean {
    if (this.orderConfirmationService.canActivate()) {
      return true;
    }

    this.router.navigate(['/home']);
    return false;
  }
}
