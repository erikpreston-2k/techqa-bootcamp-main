import { test, expect } from '@playwright/test';
import { HomePage } from './pages/HomePage';
import { GameDetailPage } from './pages/GameDetailPage';
import { BasketPage } from './pages/BasketPage';

test('Searching for Valdren and adding 2 copies to the basket', async ({ page }) => {

  const homePage = new HomePage(page);
  const gameDetailPage = new GameDetailPage(page);
  const basketPage = new BasketPage(page);

  /*
   * TODO: Replace the five statements below with the equivalent code using the HomePage class.
   * This class has been provided for you in the pages directory,
   * and all of its methods have been implemented for you already.
   */
  await homePage.goto();
  await homePage.searchFor('Valdren');
  await homePage.openGame('Ashes of Valdren');
  await expect(homePage.basketCount).toHaveText('0');

  // await page.goto('/');

  // await expect(page.getByTestId('basket-count')).toHaveText('0');
  // await page.getByLabel('Search').fill('Valdren');
  // await page.getByRole('button', { name: 'Go' }).click();
  // await page.getByRole('link', { name: 'Ashes of Valdren', exact: true }).click();

  /*
   * TODO: Replace the four statements below with the equivalent code using the GameDetailPage class.
   * This class has been provided for you in the pages directory.
   * You will need to implement one method in the GameDetailPage class yourself to complete this task.
   */

  await gameDetailPage.addToBasket(2);
  // await page.getByLabel('Quantity').selectOption('2');
  // await page.getByRole('button', { name: 'Add to basket' }).click();

  await expect(gameDetailPage.basketCount).toHaveText('2');
  // await expect(page.getByTestId('basket-count')).toHaveText('2');

  // await page.getByRole('link', { name: 'View basket' }).click();
  await gameDetailPage.goToBasket();
  /*
   * TODO: Replace the five statements below with the equivalent code using the BasketPage class.
   * You will need to implement the BasketPage class yourself to complete this task.
   * Since we're only reading values from the page, you will only need to implement
   * a constructor and the five properties below for this class, no methods are required.
   */
  await expect(basketPage.basketCount).toHaveCount(1);
  await expect(basketPage.title).toHaveText('Ashes of Valdren');
  await expect(basketPage.quantity).toHaveValue('2');
  await expect(basketPage.lineTotal).toHaveText('$119.98');
  await expect(basketPage.basketTotal).toHaveText('$119.98');
  
  // await expect(page.getByTestId('basket-line')).toHaveCount(1);
  // await expect(page.getByTestId('line-title')).toHaveText('Ashes of Valdren');
  // await expect(page.getByTestId('line-quantity')).toHaveValue('2');
  // await expect(page.getByTestId('line-total')).toHaveText('$119.98');
  // await expect(page.getByTestId('basket-total')).toHaveText('$119.98');
});
