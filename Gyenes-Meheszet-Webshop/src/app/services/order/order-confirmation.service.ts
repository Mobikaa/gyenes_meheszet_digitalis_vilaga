import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class OrderConfirmationService {
  private orderId: number | null = null;
  private allowed = false;

  allow(orderId: number): void {
    this.orderId = orderId;
    this.allowed = true;
  }

  canActivate(): boolean {
    return this.allowed && this.orderId !== null;
  }

  consumeOrderId(): number | null {
    const id = this.orderId;
    this.orderId = null;
    this.allowed = false;
    return id;
  }

  clear(): void {
    this.orderId = null;
    this.allowed = false;
  }
}
