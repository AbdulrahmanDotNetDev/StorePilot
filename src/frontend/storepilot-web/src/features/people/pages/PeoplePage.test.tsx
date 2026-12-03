import type { ReactNode } from 'react'
import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { beforeEach, describe, expect, it, vi } from 'vitest'

import {
  createPerson,
  getPerson,
  setPersonRoles,
  updatePerson,
} from '../api/peopleApi'
import { usePeople } from '../hooks/usePeople'

import type {
  PagedResult,
  Person,
  PersonListItem,
} from '../types/people'

import PeoplePage from './PeoplePage'

vi.mock('../hooks/usePeople', () => ({
  usePeople: vi.fn(),
}))

vi.mock('../api/peopleApi', () => ({
  createPerson: vi.fn(),
  getPerson: vi.fn(),
  setPersonRoles: vi.fn(),
  updatePerson: vi.fn(),
}))

vi.mock('../../layout/AppLayout', () => ({
  default: ({ children }: { children: ReactNode }) => <>{children}</>,
}))

const mockedUsePeople = vi.mocked(usePeople)
const mockedCreatePerson = vi.mocked(createPerson)
const mockedGetPerson = vi.mocked(getPerson)
const mockedSetPersonRoles = vi.mocked(setPersonRoles)
const mockedUpdatePerson = vi.mocked(updatePerson)

const person: Person = {
  id: 1,
  name: 'أحمد محمد',
  phone: '01000000000',
  address: 'القاهرة',
  createdAtUtc: '2026-12-01T10:00:00Z',
  notes: null,
  customer: {
    isActive: true,
    createdAtUtc: '2026-12-01T10:00:00Z',
  },
  supplier: null,
}

const people: PagedResult<PersonListItem> = {
  items: [
    {
      id: 1,
      name: 'أحمد محمد',
      phone: '01000000000',
      customer: { isActive: true },
      supplier: null,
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

describe('PeoplePage', () => {
  beforeEach(() => {
    vi.resetAllMocks()

    mockedUsePeople.mockReturnValue({
      data: people,
      isLoading: false,
      error: null,
      retry,
    })

    mockedCreatePerson.mockResolvedValue(person)
    mockedGetPerson.mockResolvedValue(person)
    mockedUpdatePerson.mockResolvedValue(person)
    mockedSetPersonRoles.mockResolvedValue(person)
  })

  it('displays people and their roles', () => {
    render(<PeoplePage />)

    expect(screen.getByText('أحمد محمد')).toBeInTheDocument()
    expect(screen.getByText('01000000000')).toBeInTheDocument()
    expect(screen.getByText('عميل - نشط')).toBeInTheDocument()
    expect(screen.getByText('إجمالي النتائج: 1')).toBeInTheDocument()
  })

  it('applies search and role filters', async () => {
    const user = userEvent.setup()

    render(<PeoplePage />)

    await user.type(
      screen.getByRole('searchbox', { name: 'البحث عن شخص' }),
      'محمد',
    )

    await user.click(screen.getByRole('button', { name: 'بحث' }))

    await waitFor(() => {
      expect(mockedUsePeople).toHaveBeenLastCalledWith(
        expect.objectContaining({
          search: 'محمد',
          roleFilter: 'All',
          pageNumber: 1,
          pageSize: 10,
        }),
      )
    })

    await user.selectOptions(
      screen.getByDisplayValue('كل الأشخاص'),
      'Customers',
    )

    await waitFor(() => {
      expect(mockedUsePeople).toHaveBeenLastCalledWith(
        expect.objectContaining({
          search: 'محمد',
          roleFilter: 'Customers',
          pageNumber: 1,
          pageSize: 10,
        }),
      )
    })
  })

  it('creates a person and refreshes the list', async () => {
    const user = userEvent.setup()

    render(<PeoplePage />)

    await user.click(
      screen.getByRole('button', { name: 'إضافة شخص' }),
    )

    await user.type(
      screen.getByLabelText('الاسم *'),
      'محمد علي',
    )

    await user.type(
      screen.getByLabelText('رقم الهاتف'),
      '01111111111',
    )

    await user.click(
      screen.getByRole('checkbox', { name: 'عميل' }),
    )

    await user.click(
      screen.getByRole('button', { name: /^إضافة$/ }),
    )

    await waitFor(() => {
      expect(mockedCreatePerson).toHaveBeenCalledWith({
        name: 'محمد علي',
        phone: '01111111111',
        address: null,
        notes: null,
        isCustomer: true,
        isSupplier: false,
      })
    })

    await waitFor(() => {
      expect(retry).toHaveBeenCalled()
    })

    expect(
      screen.queryByText('إضافة شخص جديد'),
    ).not.toBeInTheDocument()
  })

  it('loads a person, updates their data and changes roles', async () => {
    const user = userEvent.setup()

    render(<PeoplePage />)

    await user.click(
      screen.getByRole('button', { name: 'تعديل' }),
    )

    expect(mockedGetPerson).toHaveBeenCalledWith(1)

    expect(
      await screen.findByDisplayValue('أحمد محمد'),
    ).toBeInTheDocument()

    const nameInput = screen.getByLabelText('الاسم *')

    await user.clear(nameInput)
    await user.type(nameInput, 'أحمد علي')

    await user.click(
      screen.getByRole('checkbox', { name: 'مورد' }),
    )

    await user.click(
      screen.getByRole('button', { name: 'حفظ التعديلات' }),
    )

    await waitFor(() => {
      expect(mockedUpdatePerson).toHaveBeenCalledWith(1, {
        name: 'أحمد علي',
        phone: '01000000000',
        address: 'القاهرة',
        notes: null,
      })
    })

    expect(mockedSetPersonRoles).toHaveBeenCalledWith(1, {
      isCustomer: true,
      isSupplier: true,
    })

    await waitFor(() => {
      expect(retry).toHaveBeenCalled()
    })
  })
})
