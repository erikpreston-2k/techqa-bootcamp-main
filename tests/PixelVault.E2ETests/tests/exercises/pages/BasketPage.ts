import { type Locator, type Page } from '@playwright/test';

export class BasketPage {
  private readonly page: Page;
  readonly basketCount: Locator;
  readonly title: Locator;
  readonly quantity: Locator;
  readonly lineTotal: Locator;
  readonly basketTotal: Locator;

  constructor(page: Page) {
    this.page = page;
    this.basketCount = page.getByTestId('basket-count');
    this.title = page.getByTestId('line-title');
    this.quantity = page.getByTestId('line-quantity');
    this.lineTotal = page.getByTestId('line-total');
    this.basketTotal = page.getByTestId('basket-total');
  }

    
}