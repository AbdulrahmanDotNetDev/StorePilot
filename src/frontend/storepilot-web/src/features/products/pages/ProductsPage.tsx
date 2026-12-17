import { useEffect, useState } from 'react'
import type { SyntheticEvent } from 'react'

import {
  createProduct,
  getGroups,
  getProduct,
  getUnits,
  setProductStatus,
  updateProduct,
} from '../api/productsApi'

import ProductForm from '../components/ProductForm'

import type { ProductFormValues } from '../components/ProductForm'

import type {
  CreateProductRequest,
  Product,
  ReferenceDataItem,
  UpdateProductRequest,
} from '../types/products'

import AppLayout from '../../layout/AppLayout'
import { useProducts } from '../hooks/useProducts'

import '../styles/products.css'
import '../styles/product-form.css'

type StatusFilter = 'All' | 'Active' | 'Inactive'

const emptyForm: ProductFormValues = {
  name: '',
  salePrice: '',
  purchasePrice: '',
  unitId: 0,
  groupId: 0,
  notes: '',
}

function formatPrice(value: number) {
  return value.toFixed(2)
}

function ProductsPage() {
  const [units, setUnits] = useState<ReferenceDataItem[]>([])
  const [groups, setGroups] = useState<ReferenceDataItem[]>([])
  const [isLoadingLookups, setIsLoadingLookups] = useState(true)
  const [lookupError, setLookupError] = useState<string | null>(null)
  const [lookupRetry, setLookupRetry] = useState(0)

  const [searchInput, setSearchInput] = useState('')
  const [search, setSearch] = useState('')
  const [groupId, setGroupId] = useState<number | undefined>()
  const [statusFilter, setStatusFilter] = useState<StatusFilter>('All')
  const [pageNumber, setPageNumber] = useState(1)

  const [editingProduct, setEditingProduct] = useState<Product | null>(null)
  const [isFormOpen, setIsFormOpen] = useState(false)
  const [isLoadingProduct, setIsLoadingProduct] = useState(false)
  const [isSaving, setIsSaving] = useState(false)
  const [updatingStatusId, setUpdatingStatusId] = useState<number | null>(null)
  const [formError, setFormError] = useState<string | null>(null)
  const [pageError, setPageError] = useState<string | null>(null)

  const products = useProducts({
    search: search || undefined,
    groupId,
    isActive:
      statusFilter === 'All'
        ? undefined
        : statusFilter === 'Active',
    pageNumber,
    pageSize: 10,
  })

  useEffect(() => {
    const controller = new AbortController()

    async function loadLookups() {
      setIsLoadingLookups(true)
      setLookupError(null)
      try {
        const [unitsResult, groupsResult] = await Promise.all([
          getUnits(controller.signal),
          getGroups(controller.signal),
        ])

        if (!controller.signal.aborted) {
          setUnits(unitsResult)
          setGroups(groupsResult)
          setLookupError(null)
        }
      } catch (error) {
        if (!controller.signal.aborted) {
          setLookupError(
            error instanceof Error
              ? error.message
              : 'تعذر تحميل الوحدات والمجموعات.',
          )
        }
      } finally {
        if (!controller.signal.aborted) {
          setIsLoadingLookups(false)
        }
      }
    }

    void loadLookups()

    return () => controller.abort()
  }, [lookupRetry])

  function handleSearch(event: SyntheticEvent<HTMLFormElement>) {
    event.preventDefault()
    setPageNumber(1)
    setSearch(searchInput.trim())
  }

  function openCreateForm() {
    setEditingProduct(null)
    setFormError(null)
    setIsFormOpen(true)
  }

  async function openEditForm(id: number) {
    setPageError(null)
    setFormError(null)
    setIsFormOpen(false)
    setIsLoadingProduct(true)

    try {
      const product = await getProduct(id)

      setEditingProduct(product)
      setIsFormOpen(true)
    } catch (error) {
      setPageError(
        error instanceof Error
          ? error.message
          : 'تعذر تحميل بيانات الصنف.',
      )
    } finally {
      setIsLoadingProduct(false)
    }
  }

  async function handleSubmit(values: ProductFormValues) {
    setIsSaving(true)
    setFormError(null)

    try {
      if (!editingProduct) {
        const request: CreateProductRequest = {
          name: values.name,
          salePrice: Number(values.salePrice),
          purchasePrice: Number(values.purchasePrice),
          unitId: values.unitId,
          groupId: values.groupId,
          notes: values.notes || null,
        }

        await createProduct(request)
      } else {
        const request: UpdateProductRequest = {
          name: values.name,
          salePrice: Number(values.salePrice),
          purchasePrice: Number(values.purchasePrice),
          groupId: values.groupId,
          notes: values.notes || null,
        }

        await updateProduct(editingProduct.id, request)
      }

      setIsFormOpen(false)
      setEditingProduct(null)
      products.retry()
    } catch (error) {
      setFormError(
        error instanceof Error
          ? error.message
          : 'حدث خطأ أثناء حفظ الصنف.',
      )
    } finally {
      setIsSaving(false)
    }
  }

  async function handleStatusChange(product: {
    id: number
    isActive: boolean
  }) {
    setPageError(null)
    setUpdatingStatusId(product.id)

    try {
      await setProductStatus(product.id, {
        isActive: !product.isActive,
      })

      products.retry()
    } catch (error) {
      setPageError(
        error instanceof Error
          ? error.message
          : 'تعذر تغيير حالة الصنف.',
      )
    } finally {
      setUpdatingStatusId(null)
    }
  }

  return (
    <AppLayout
      title="الأصناف"
      description="عرض وإدارة أصناف المتجر وأسعارها ومجموعاتها."
    >
      <section className="products">
        <div className="products__page-actions">
          <button
            type="button"
            onClick={openCreateForm}
            disabled={isLoadingLookups || !!lookupError}
          >
            إضافة صنف
          </button>
        </div>

        {isLoadingLookups && (
          <p role="status">جاري تحميل الوحدات والمجموعات...</p>
        )}

        {lookupError && (
            <div
                className="products__message products__message--error"
                role="alert"
            >
                <p>{lookupError}</p>

                <button
                    type="button"
                    onClick={() => setLookupRetry(current => current + 1)}
                >
                    إعادة المحاولة
                </button>
            </div>
        )}

        {isLoadingProduct && (
          <p role="status">جاري تحميل بيانات الصنف...</p>
        )}

        {pageError && (
          <p className="products__message products__message--error" role="alert">
            {pageError}
          </p>
        )}

        {isFormOpen && (
          <section className="products__form-section">
            <h2>
              {editingProduct ? 'تعديل بيانات الصنف' : 'إضافة صنف جديد'}
            </h2>

            <ProductForm
              key={editingProduct?.id ?? 'new-product'}
              initialValues={
                editingProduct
                  ? {
                      name: editingProduct.name,
                      salePrice: String(editingProduct.salePrice),
                      purchasePrice: String(editingProduct.purchasePrice),
                      unitId: editingProduct.unitId,
                      groupId: editingProduct.groupId,
                      notes: editingProduct.notes ?? '',
                    }
                  : emptyForm
              }
              units={units}
              groups={groups}
              isEditing={!!editingProduct}
              isSubmitting={isSaving}
              error={formError}
              onSubmit={handleSubmit}
              onCancel={() => {
                setIsFormOpen(false)
                setEditingProduct(null)
              }}
            />
          </section>
        )}

        <div className="products__toolbar">
          <form className="products__search" onSubmit={handleSearch}>
            <input
              type="search"
              value={searchInput}
              onChange={event => setSearchInput(event.target.value)}
              placeholder="ابحث باسم الصنف..."
              aria-label="البحث عن صنف"
            />

            <button type="submit">بحث</button>
          </form>

          <div className="products__filters">
            <label>
              <span>المجموعة</span>
              <select
                value={groupId ?? ''}
                onChange={event => {
                  setGroupId(
                    event.target.value
                      ? Number(event.target.value)
                      : undefined,
                  )
                  setPageNumber(1)
                }}
              >
                <option value="">كل المجموعات</option>
                {groups.map(group => (
                  <option key={group.id} value={group.id}>
                    {group.name}
                  </option>
                ))}
              </select>
            </label>

            <label>
              <span>الحالة</span>
              <select
                value={statusFilter}
                onChange={event => {
                  setStatusFilter(event.target.value as StatusFilter)
                  setPageNumber(1)
                }}
              >
                <option value="All">كل الحالات</option>
                <option value="Active">نشط</option>
                <option value="Inactive">غير نشط</option>
              </select>
            </label>
          </div>
        </div>

        {products.isLoading && (
          <p className="products__message" role="status">
            جاري تحميل الأصناف...
          </p>
        )}

        {products.error && (
          <div className="products__message products__message--error" role="alert">
            <p>{products.error}</p>
            <button type="button" onClick={products.retry}>
              إعادة المحاولة
            </button>
          </div>
        )}

        {!products.isLoading && !products.error && products.data && (
          <>
            {products.data.items.length === 0 ? (
              <p className="products__message">
                لا توجد أصناف مطابقة لبحثك.
              </p>
            ) : (
              <div className="products__table-wrapper">
                <table className="products__table">
                  <thead>
                    <tr>
                      <th>اسم الصنف</th>
                      <th>سعر البيع</th>
                      <th>الوحدة</th>
                      <th>المجموعة</th>
                      <th>الحالة</th>
                      <th>الإجراءات</th>
                    </tr>
                  </thead>

                  <tbody>
                    {products.data.items.map(product => (
                      <tr key={product.id}>
                        <td>{product.name}</td>
                        <td>{formatPrice(product.salePrice)}</td>
                        <td>{product.unitName}</td>
                        <td>{product.groupName}</td>
                        <td>
                          <span
                            className={`products__status products__status--${
                              product.isActive ? 'active' : 'inactive'
                            }`}
                          >
                            {product.isActive ? 'نشط' : 'غير نشط'}
                          </span>
                        </td>
                        <td className="products__row-actions">
                          <button
                            type="button"
                            onClick={() => openEditForm(product.id)}
                          >
                            تعديل
                          </button>

                          <button
                            type="button"
                            className="products__status-button"
                            disabled={updatingStatusId === product.id}
                            onClick={() => handleStatusChange(product)}
                          >
                            {updatingStatusId === product.id
                              ? 'جاري التحديث...'
                              : product.isActive
                                ? 'تعطيل'
                                : 'تفعيل'}
                          </button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}

            <div className="products__pagination">
              <span>إجمالي النتائج: {products.data.totalCount}</span>

              <div className="products__pagination-controls">
                <button
                  type="button"
                  disabled={!products.data.hasPreviousPage}
                  onClick={() => setPageNumber(page => page - 1)}
                >
                  السابق
                </button>

                <span>
                  {products.data.pageNumber} من{' '}
                  {Math.max(products.data.totalPages, 1)}
                </span>

                <button
                  type="button"
                  disabled={!products.data.hasNextPage}
                  onClick={() => setPageNumber(page => page + 1)}
                >
                  التالي
                </button>
              </div>
            </div>
          </>
        )}
      </section>
    </AppLayout>
  )
}

export default ProductsPage
