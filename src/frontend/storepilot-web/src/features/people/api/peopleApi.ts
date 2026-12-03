import { get, post, put } from '../../../shared/api/apiClient'

import type {
  CreatePersonRequest,
  GetPeopleParams,
  PagedResult,
  Person,
  PersonListItem,
  SetPersonRolesRequest,
  UpdatePersonRequest,
} from '../types/people'

export function getPeople(
  params: GetPeopleParams = {},
  signal?: AbortSignal,
): Promise<PagedResult<PersonListItem>> {
  const query = new URLSearchParams()

  if (params.search) query.set('search', params.search)
  if (params.roleFilter) query.set('roleFilter', params.roleFilter)
  if (params.isRoleActive !== undefined) {
    query.set('isRoleActive', String(params.isRoleActive))
  }
  if (params.pageNumber !== undefined) {
    query.set('pageNumber', String(params.pageNumber))
  }
  if (params.pageSize !== undefined) {
    query.set('pageSize', String(params.pageSize))
  }

  const queryString = query.toString()

  return get(
    `/people${queryString ? `?${queryString}` : ''}`,
    signal,
  )
}

export function getPerson(
  id: number,
  signal?: AbortSignal,
): Promise<Person> {
  return get(`/people/${id}`, signal)
}

export function createPerson(
  data: CreatePersonRequest,
): Promise<Person> {
  return post('/people', data)
}

export function updatePerson(
  id: number,
  data: UpdatePersonRequest,
): Promise<Person> {
  return put(`/people/${id}`, data)
}

export function setPersonRoles(
  id: number,
  data: SetPersonRolesRequest,
): Promise<Person> {
  return put(`/people/${id}/roles`, data)
}
