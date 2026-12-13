import { useState, type FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import { LoadingOverlay } from '../components/LoadingOverlay'
import { MessageModal } from '../components/MessageModal'

type LoginResponse = {
  accessToken: string
  role: string
}

type ProblemDetails = {
  detail?: string
  title?: string
}

export const Login = () => {
  const navigate = useNavigate()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [errorMessage, setErrorMessage] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setErrorMessage('')
    setIsSubmitting(true)

    try {
      const response = await fetch('/api/users/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email, password }),
      })
      const result = await response.json().catch(() => null) as
        | LoginResponse
        | ProblemDetails
        | null

      if (!response.ok) {
        const message =
          result && 'detail' in result && result.detail
            ? result.detail
            : result && 'title' in result && result.title
              ? result.title
              : 'Unable to sign in. Check your email and password.'
        throw new Error(message)
      }

      if (
        !result ||
        !('accessToken' in result) ||
        !result.accessToken ||
        !('role' in result)
      ) {
        throw new Error('The server returned an invalid login response.')
      }

      sessionStorage.setItem('accessToken', result.accessToken)
      navigate(result.role.toLowerCase() === 'admin' ? '/admin-portal' : '/student-portal')
    } catch (requestError: unknown) {
      setErrorMessage(
        requestError instanceof Error
          ? requestError.message
          : 'Unable to sign in. Please try again.',
      )
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <>
      <LoadingOverlay isLoading={isSubmitting} message="Signing in..." />
      {errorMessage && (
        <MessageModal
          title="Sign in failed"
          message={errorMessage}
          onClose={() => setErrorMessage('')}
        />
      )}
      <main className="flex min-h-screen items-center justify-center bg-slate-50 px-4 py-10 text-slate-900 dark:bg-slate-950 dark:text-slate-100">
        <section
          aria-labelledby="login-title"
          className="w-full max-w-md rounded-2xl border border-slate-200 bg-white p-8 shadow-lg shadow-slate-900/5 dark:border-slate-800 dark:bg-slate-900 dark:shadow-black/20 sm:p-10"
        >
          <div className="mb-8">
            <p className="mb-2 text-sm font-semibold uppercase tracking-wider text-green-700 dark:text-green-400">
              Student Registration
            </p>
            <h1
              id="login-title"
              className="text-3xl font-bold tracking-tight text-slate-900 dark:text-white"
            >
              Sign in
            </h1>
            <p className="mt-2 text-sm text-slate-600 dark:text-slate-400">
              Enter your account details to continue.
            </p>
          </div>

          <form onSubmit={handleSubmit} className="space-y-5">
            <div>
              <label
                htmlFor="email"
                className="mb-1.5 block text-sm font-medium text-slate-700 dark:text-slate-300"
              >
                Email
              </label>
              <input
                id="email"
                name="email"
                type="email"
                autoComplete="email"
                required
                value={email}
                onChange={(event) => setEmail(event.target.value)}
                className="h-11 w-full rounded-lg border border-slate-300 bg-white px-3 text-sm text-slate-900 outline-none transition placeholder:text-slate-400 focus:border-green-600 focus:ring-2 focus:ring-green-600/20 dark:border-slate-700 dark:bg-slate-950 dark:text-slate-100 dark:placeholder:text-slate-500 dark:focus:border-green-500 dark:focus:ring-green-500/20"
              />
            </div>

            <div>
              <label
                htmlFor="password"
                className="mb-1.5 block text-sm font-medium text-slate-700 dark:text-slate-300"
              >
                Password
              </label>
              <input
                id="password"
                name="password"
                type="password"
                autoComplete="current-password"
                required
                value={password}
                onChange={(event) => setPassword(event.target.value)}
                className="h-11 w-full rounded-lg border border-slate-300 bg-white px-3 text-sm text-slate-900 outline-none transition placeholder:text-slate-400 focus:border-green-600 focus:ring-2 focus:ring-green-600/20 dark:border-slate-700 dark:bg-slate-950 dark:text-slate-100 dark:placeholder:text-slate-500 dark:focus:border-green-500 dark:focus:ring-green-500/20"
              />
            </div>

            <button
              type="submit"
              disabled={isSubmitting}
              className="h-11 w-full rounded-lg bg-green-600 px-4 text-sm font-semibold text-white transition hover:bg-green-700 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-green-600 disabled:cursor-not-allowed disabled:opacity-60 dark:bg-green-500 dark:hover:bg-green-400 dark:focus-visible:outline-green-400"
            >
              Sign in
            </button>
          </form>
        </section>
      </main>
    </>
  )
}