import { useState } from 'react'
import type { SyntheticEvent } from 'react'

import AppLayout from '../../layout/AppLayout'
import { usePeople } from '../hooks/usePeople'

import type { PersonRoleFilter } from '../types/people'

import '../styles/people.css'

interface PeoplePageProps {
  initialRoleFilter: PersonRoleFilter
}

type RoleStatusFilter = 'All' | 'Active' | 'Inactive'

function getRoleLabel(
  role: 'customer' | 'supplier',
  isActive: boolean,
) {
  const name = role === 'customer' ? 'عميل' : 'مورد'

  return (
    <span
      className={`people__role people__role--${isActive ? 'active' : 'inactive'}`}
    >
      {name} - {isActive ? 'نشط' : 'غير نشط'}
    </span>
  )
}

function PeoplePage({ initialRoleFilter }: PeoplePageProps) {
  const [roleFilter, setRoleFilter] =
    useState<PersonRoleFilter>(initialRoleFilter)

  const [statusFilter, setStatusFilter] =
    useState<RoleStatusFilter>('All')

  const [searchInput, setSearchInput] = useState('')
  const [search, setSearch] = useState('')
  const [pageNumber, setPageNumber] = useState(1)

  const people = usePeople({
    search: search || undefined,
    roleFilter,
    isRoleActive:
      roleFilter !== 'All' && statusFilter !== 'All'
        ? statusFilter === 'Active'
        : undefined,
    pageNumber,
    pageSize: 10,
  })

  const pageTitle =
    roleFilter === 'Customers'
      ? 'العملاء'
      : roleFilter === 'Suppliers'
        ? 'الموردون'
        : 'الأشخاص'

  function handleSearch(event: SyntheticEvent<HTMLFormElement>) {
    event.preventDefault()
    setPageNumber(1)
    setSearch(searchInput.trim())
  }

  function handleRoleFilterChange(value: PersonRoleFilter) {
    setRoleFilter(value)
    setStatusFilter('All')
    setPageNumber(1)
  }

  function handleStatusFilterChange(value: RoleStatusFilter) {
    setStatusFilter(value)
    setPageNumber(1)
  }

  return (
    <AppLayout
      title={pageTitle}
      description="عرض وإدارة بيانات العملاء والموردين."
    >
      <section className="people">
        <div className="people__toolbar">
          <form
            className="people__search"
            onSubmit={handleSearch}
          >
            <input
              type="search"
              value={searchInput}
              onChange={(event) => setSearchInput(event.target.value)}
              placeholder="ابحث بالاسم أو رقم الهاتف..."
              aria-label="البحث عن شخص"
            />

            <button type="submit">
              بحث
            </button>
          </form>

          <div className="people__filters">
            <label>
              <span>نوع الدور</span>

              <select
                value={roleFilter}
                onChange={(event) =>
                  handleRoleFilterChange(
                    event.target.value as PersonRoleFilter,
                  )
                }
              >
                <option value="All">كل الأشخاص</option>
                <option value="Customers">العملاء</option>
                <option value="Suppliers">الموردون</option>
              </select>
            </label>

            <label>
              <span>حالة الدور</span>

              <select
                value={statusFilter}
                disabled={roleFilter === 'All'}
                onChange={(event) =>
                  handleStatusFilterChange(
                    event.target.value as RoleStatusFilter,
                  )
                }
              >
                <option value="All">كل الحالات</option>
                <option value="Active">نشط</option>
                <option value="Inactive">غير نشط</option>
              </select>
            </label>
          </div>
        </div>

        {people.isLoading && (
          <p className="people__message" role="status">
            جاري تحميل البيانات...
          </p>
        )}

        {people.error && (
          <div className="people__message people__message--error" role="alert">
            <p>{people.error}</p>

            <button type="button" onClick={people.retry}>
              إعادة المحاولة
            </button>
          </div>
        )}

        {!people.isLoading && !people.error && people.data && (
          <>
            {people.data.items.length === 0 ? (
              <p className="people__message">
                لا توجد نتائج مطابقة لبحثك.
              </p>
            ) : (
              <div className="people__table-wrapper">
                <table className="people__table">
                  <thead>
                    <tr>
                      <th>الاسم</th>
                      <th>رقم الهاتف</th>
                      <th>دور العميل</th>
                      <th>دور المورد</th>
                    </tr>
                  </thead>

                  <tbody>
                    {people.data.items.map((person) => (
                      <tr key={person.id}>
                        <td>{person.name}</td>
                        <td>{person.phone || '—'}</td>
                        <td>
                          {person.customer
                            ? getRoleLabel(
                                'customer',
                                person.customer.isActive,
                              )
                            : '—'}
                        </td>
                        <td>
                          {person.supplier
                            ? getRoleLabel(
                                'supplier',
                                person.supplier.isActive,
                              )
                            : '—'}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}

            <div className="people__pagination">
              <span>
                إجمالي النتائج: {people.data.totalCount}
              </span>

              <div className="people__pagination-controls">
                <button
                  type="button"
                  disabled={!people.data.hasPreviousPage}
                  onClick={() => setPageNumber((page) => page - 1)}
                >
                  السابق
                </button>

                <span>
                  {people.data.pageNumber} من{' '}
                  {Math.max(people.data.totalPages, 1)}
                </span>

                <button
                  type="button"
                  disabled={!people.data.hasNextPage}
                  onClick={() => setPageNumber((page) => page + 1)}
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

export default PeoplePage
