import type { ReactNode } from 'react'
import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { beforeEach, describe, expect, it, vi } from 'vitest'

import {
  createProduct,
  getGroups,
  getProduct,
  getUnits,
  setProductStatus,
  updateProduct,
} from '../api/productsApi'
import { useProducts } from '../hooks/useProducts'

import type {
  PagedResult,
  Product,
  ProductListItem,
} from '../types/products'

import ProductsPage from './ProductsPage'

vi.mock('../hooks/useProducts', () => ({
  useProducts: vi.fn(),
}))

vi.mock('../api/productsApi', () => ({
  createProduct: vi.fn(),
  getGroups: vi.fn(),
  getProduct: vi.fn(),
  getUnits: vi.fn(),
  setProductStatus: vi.fn(),
  updateProduct: vi.fn(),
}))

vi.mock('../../layout/AppLayout', () => ({
  default: ({ children }: { children: ReactNode }) => <>{children}</>,
}))

const mockedUseProducts = vi.mocked(useProducts)
const mockedCreateProduct = vi.mocked(createProduct)
const mockedGetProduct = vi.mocked(getProduct)
const mockedUpdateProduct = vi.mocked(updateProduct)
const mockedSetProductStatus = vi.mocked(setProductStatus)
const mockedGetUnits = vi.mocked(getUnits)
const mockedGetGroups = vi.mocked(getGroups)

const product: Product = {
  id: 1,
  name: 'محبس',
  salePrice: 50,
  purchasePrice: 35,
  unitId: 1,
  unitName: 'قطعة',
  groupId: 1,
  groupName: 'نواكل',
  createdAt: '2026-12-01T10:00:00Z',
  isActive: true,
  notes: null,
}

const products: PagedResult<ProductListItem> = {
  items: [
    {
      id: 1,
      name: 'محبس',
      salePrice: 50,
      unitId: 1,
      unitName: 'قطعة',
      groupId: 1,
      groupName: 'نواكل',
      isActive: true,
    },
  ],
  pageNumber: 1,
  pageSize: 10,
  totalCount: 1,
  totalPages: 1,
  hasPreviousPage: false,
  hasNextPage: false,
}

const retry = vi.fn()

describe('ProductsPage', () => {
  beforeEach(() => {
    vi.resetAllMocks()

    mockedUseProducts.mockReturnValue({
      data: products,
      isLoading: false,
      error: null,
      retry,
    })

    mockedGetUnits.mockResolvedValue([
      { id: 1, name: 'قطعة' },
      { id: 2, name: 'متر' },
    ])

    mockedGetGroups.mockResolvedValue([
      { id: 1, name: 'نواكل' },
    ])

    mockedGetProduct.mockResolvedValue(product)
    mockedCreateProduct.mockResolvedValue(product)
    mockedUpdateProduct.mockResolvedValue(product)
    mockedSetProductStatus.mockResolvedValue(product)
  })

  it('displays products and their details', () => {
    render(<ProductsPage />)

    expect(screen.getByText('محبس')).toBeInTheDocument()
    expect(screen.getByText('50.00')).toBeInTheDocument()
    expect(screen.getByText('قطعة')).toBeInTheDocument()
    expect(screen.getByText('نواكل')).toBeInTheDocument()
    expect(screen.getByText('إجمالي النتائج: 1')).toBeInTheDocument()
  })

  it('creates a product and refreshes the list', async () => {
    const user = userEvent.setup()

    render(<ProductsPage />)

    await waitFor(() => {
        expect(
            screen.getByRole('button', { name: 'إضافة صنف' }),
        ).toBeEnabled()
    })

    await user.click(
      screen.getByRole('button', { name: 'إضافة صنف' }),
    )

    await user.type(
      await screen.findByLabelText('اسم الصنف *'),
      'محبس جديد',
    )

    await user.type(
      screen.getByLabelText('سعر البيع *'),
      '60',
    )

    await user.type(
      screen.getByLabelText('سعر الشراء *'),
      '40',
    )

    await user.selectOptions(
      screen.getByLabelText('الوحدة *'),
      '1',
    )

    await user.selectOptions(
      screen.getByLabelText('المجموعة *'),
      '1',
    )

    await user.click(
      screen.getByRole('button', { name: 'إضافة الصنف' }),
    )

    await waitFor(() => {
      expect(mockedCreateProduct).toHaveBeenCalledWith({
        name: 'محبس جديد',
        salePrice: 60,
        purchasePrice: 40,
        unitId: 1,
        groupId: 1,
        notes: null,
      })
    })

    expect(retry).toHaveBeenCalled()
  })

  it('updates a product without sending its unitId', async () => {
    const user = userEvent.setup()

    render(<ProductsPage />)

    await waitFor(() => {
        expect(
            screen.getByRole('button', { name: 'إضافة صنف' }),
        ).toBeEnabled()
    })

    await user.click(
      screen.getByRole('button', { name: 'تعديل' }),
    )

    expect(mockedGetProduct).toHaveBeenCalledWith(1)

    await user.clear(
      await screen.findByLabelText('اسم الصنف *'),
    )

    await user.type(
      screen.getByLabelText('اسم الصنف *'),
      'محبس معدل',
    )

    await user.click(
      screen.getByRole('button', { name: 'حفظ التعديلات' }),
    )

    await waitFor(() => {
      expect(mockedUpdateProduct).toHaveBeenCalledWith(1, {
        name: 'محبس معدل',
        salePrice: 50,
        purchasePrice: 35,
        groupId: 1,
        notes: null,
      })
    })

    expect(retry).toHaveBeenCalled()
  })

  it('changes product status and refreshes the list', async () => {
    const user = userEvent.setup()

    render(<ProductsPage />)

    await user.click(
      screen.getByRole('button', { name: 'تعطيل' }),
    )

    await waitFor(() => {
      expect(mockedSetProductStatus).toHaveBeenCalledWith(1, {
        isActive: false,
      })
    })

    expect(retry).toHaveBeenCalled()
  })
})
