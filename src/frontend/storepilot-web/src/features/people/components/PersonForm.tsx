import { useState } from 'react'
import type { SyntheticEvent } from 'react'

export interface PersonFormValues {
  name: string
  phone: string
  address: string
  notes: string
  isCustomer: boolean
  isSupplier: boolean
}

interface PersonFormProps {
  initialValues: PersonFormValues
  submitLabel: string
  isSubmitting: boolean
  error: string | null
  onSubmit: (values: PersonFormValues) => void
  onCancel: () => void
}

function PersonForm({
  initialValues,
  submitLabel,
  isSubmitting,
  error,
  onSubmit,
  onCancel,
}: PersonFormProps) {
  const [values, setValues] = useState(initialValues)

  function handleSubmit(event: SyntheticEvent<HTMLFormElement>) {
    event.preventDefault()

    onSubmit({
      ...values,
      name: values.name.trim(),
      phone: values.phone.trim(),
      address: values.address.trim(),
      notes: values.notes.trim(),
    })
  }

  return (
    <form className="person-form" onSubmit={handleSubmit}>
      <div className="person-form__field">
        <label htmlFor="person-name">الاسم *</label>
        <input
          id="person-name"
          value={values.name}
          onChange={(event) =>
            setValues({ ...values, name: event.target.value })
          }
          maxLength={100}
          required
          autoFocus
        />
      </div>

      <div className="person-form__field">
        <label htmlFor="person-phone">رقم الهاتف</label>
        <input
          id="person-phone"
          type="tel"
          value={values.phone}
          onChange={(event) =>
            setValues({ ...values, phone: event.target.value })
          }
          maxLength={20}
        />
      </div>

      <div className="person-form__field">
        <label htmlFor="person-address">العنوان</label>
        <input
          id="person-address"
          value={values.address}
          onChange={(event) =>
            setValues({ ...values, address: event.target.value })
          }
          maxLength={250}
        />
      </div>

      <div className="person-form__field">
        <label htmlFor="person-notes">ملاحظات</label>
        <textarea
          id="person-notes"
          value={values.notes}
          onChange={(event) =>
            setValues({ ...values, notes: event.target.value })
          }
          maxLength={500}
          rows={3}
        />
      </div>

      <fieldset className="person-form__roles">
        <legend>الأدوار</legend>

        <label>
          <input
            type="checkbox"
            checked={values.isCustomer}
            onChange={(event) =>
              setValues({
                ...values,
                isCustomer: event.target.checked,
              })
            }
          />
          عميل
        </label>

        <label>
          <input
            type="checkbox"
            checked={values.isSupplier}
            onChange={(event) =>
              setValues({
                ...values,
                isSupplier: event.target.checked,
              })
            }
          />
          مورد
        </label>
      </fieldset>

      {error && (
        <p className="person-form__error" role="alert">
          {error}
        </p>
      )}

      <div className="person-form__actions">
        <button type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'جاري الحفظ...' : submitLabel}
        </button>

        <button
          type="button"
          className="person-form__cancel"
          onClick={onCancel}
          disabled={isSubmitting}
        >
          إلغاء
        </button>
      </div>
    </form>
  )
}

export default PersonForm
