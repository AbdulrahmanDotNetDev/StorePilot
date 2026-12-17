import { useState } from 'react'
import type { SyntheticEvent } from 'react'

import type {
  ReferenceDataItem,
} from '../types/products'

export interface ProductFormValues {
  name: string
  salePrice: string
  purchasePrice: string
  unitId: number
  groupId: number
  notes: string
}

interface ProductFormProps {
  initialValues: ProductFormValues
  units: ReferenceDataItem[]
  groups: ReferenceDataItem[]
  isEditing: boolean
  isSubmitting: boolean
  error: string | null
  onSubmit: (values: ProductFormValues) => void
  onCancel: () => void
}

function ProductForm({
  initialValues,
  units,
  groups,
  isEditing,
  isSubmitting,
  error,
  onSubmit,
  onCancel,
}: ProductFormProps) {
  const [values, setValues] = useState(initialValues)

  function handleSubmit(event: SyntheticEvent<HTMLFormElement>) {
    event.preventDefault()

    onSubmit({
      ...values,
      name: values.name.trim(),
      notes: values.notes.trim(),
    })
  }

  return (
    <form className="product-form" onSubmit={handleSubmit}>
      <div className="product-form__field">
        <label htmlFor="product-name">اسم الصنف *</label>
        <input
          id="product-name"
          value={values.name}
          onChange={event =>
            setValues({ ...values, name: event.target.value })
          }
          maxLength={50}
          required
          autoFocus
        />
      </div>

      <div className="product-form__row">
        <div className="product-form__field">
          <label htmlFor="product-sale-price">سعر البيع *</label>
          <input
            id="product-sale-price"
            type="number"
            min="0"
            step="0.01"
            value={values.salePrice}
            onChange={event =>
              setValues({ ...values, salePrice: event.target.value })
            }
            required
          />
        </div>

        <div className="product-form__field">
          <label htmlFor="product-purchase-price">سعر الشراء *</label>
          <input
            id="product-purchase-price"
            type="number"
            min="0"
            step="0.01"
            value={values.purchasePrice}
            onChange={event =>
              setValues({ ...values, purchasePrice: event.target.value })
            }
            required
          />
        </div>
      </div>

      <div className="product-form__row">
        <div className="product-form__field">
          <label htmlFor="product-unit">الوحدة *</label>

          {isEditing ? (
            <input
              id="product-unit"
              value={units.find(unit => unit.id === values.unitId)?.name ?? ''}
              readOnly
            />
          ) : (
            <select
              id="product-unit"
              value={values.unitId || ''}
              onChange={event =>
                setValues({
                  ...values,
                  unitId: Number(event.target.value),
                })
              }
              required
            >
              <option value="">اختر الوحدة</option>
              {units.map(unit => (
                <option key={unit.id} value={unit.id}>
                  {unit.name}
                </option>
              ))}
            </select>
          )}
        </div>

        <div className="product-form__field">
          <label htmlFor="product-group">المجموعة *</label>
          <select
            id="product-group"
            value={values.groupId || ''}
            onChange={event =>
              setValues({
                ...values,
                groupId: Number(event.target.value),
              })
            }
            required
          >
            <option value="">اختر المجموعة</option>
            {groups.map(group => (
              <option key={group.id} value={group.id}>
                {group.name}
              </option>
            ))}
          </select>
        </div>
      </div>

      <div className="product-form__field">
        <label htmlFor="product-notes">ملاحظات</label>
        <textarea
          id="product-notes"
          value={values.notes}
          onChange={event =>
            setValues({ ...values, notes: event.target.value })
          }
          maxLength={100}
          rows={3}
        />
      </div>

      {error && (
        <p className="product-form__error" role="alert">
          {error}
        </p>
      )}

      <div className="product-form__actions">
        <button type="submit" disabled={isSubmitting}>
          {isSubmitting
            ? 'جاري الحفظ...'
            : isEditing
              ? 'حفظ التعديلات'
              : 'إضافة الصنف'}
        </button>

        <button
          type="button"
          className="product-form__cancel"
          onClick={onCancel}
          disabled={isSubmitting}
        >
          إلغاء
        </button>
      </div>
    </form>
  )
}

export default ProductForm
