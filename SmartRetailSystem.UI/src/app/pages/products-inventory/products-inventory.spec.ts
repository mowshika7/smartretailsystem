import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProductsInventory } from './products-inventory';

describe('ProductsInventory', () => {
  let component: ProductsInventory;
  let fixture: ComponentFixture<ProductsInventory>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductsInventory],
    }).compileComponents();

    fixture = TestBed.createComponent(ProductsInventory);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
