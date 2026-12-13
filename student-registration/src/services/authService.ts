export type LoginRequest = {
  email: string
  password: string
}

export type LoginResponse = {
  accessToken: string
  role: string
}

const isRecord = (value: unknown): value is Record<string, unknown> =>
  typeof value === 'object' && value !== null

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
