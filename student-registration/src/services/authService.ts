export type LoginRequest = {
  email: string
  password: string
}

export type LoginResponse = {
  accessToken: string
  role: string
}

export type UserInfo = {
  id: number
  firstName: string
  lastName: string
  email: string
}

const isRecord = (value: unknown): value is Record<string, unknown> =>
  typeof value === 'object' && value !== null

const isUserInfo = (value: unknown): value is UserInfo =>
  isRecord(value) &&
  typeof value.id === 'number' &&
  typeof value.firstName === 'string' &&
  typeof value.lastName === 'string' &&
  typeof value.email === 'string'

const isLoginResponse = (value: unknown): value is LoginResponse =>
  isRecord(value) &&
  typeof value.accessToken === 'string' &&
  value.accessToken.length > 0 &&
  typeof value.role === 'string'

const getProblemMessage = (value: unknown): string | undefined => {
  if (!isRecord(value)) {
    return undefined
  }

  if (typeof value.detail === 'string' && value.detail) {
    return value.detail
  }

  return typeof value.title === 'string' ? value.title : undefined
}

export const getUserInfo = async (): Promise<UserInfo> => {
  const accessToken = sessionStorage.getItem('accessToken')
  if (!accessToken) {
    throw new Error('You must be signed in to view your user information.')
  }

  const response = await fetch('/api/users', {
    headers: { Authorization: `Bearer ${accessToken}` },
  })
  const result: unknown = await response.json().catch(() => null)

  if (!response.ok) {
    throw new Error(
      getProblemMessage(result) || `Unable to retrieve user information (HTTP ${response.status}).`,
    )
  }

  if (!isUserInfo(result)) {
    throw new Error('The server returned invalid user information.')
  }

  return result
}

export const loginUser = async ({ email, password }: LoginRequest): Promise<LoginResponse> => {
  const response = await fetch('/api/users/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ email, password }),
  })
  const result: unknown = await response.json().catch(() => null)

  if (!response.ok) {
    throw new Error(
      getProblemMessage(result) || 'Unable to sign in. Check your email and password.',
    )
  }

  if (!isLoginResponse(result)) {
    throw new Error('The server returned an invalid login response.')
  }

  return result
}
