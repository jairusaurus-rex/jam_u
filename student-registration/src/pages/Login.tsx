import { useEffect, useState, type FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'

type Theme = 'light' | 'dark'

type LoginResponse = {
  accessToken: string
  role: string
}

type ProblemDetails = {
  detail?: string
  title?: string
}

const getInitialTheme = (): Theme => {
  const savedTheme = localStorage.getItem('theme')
  if (savedTheme === 'light' || savedTheme === 'dark') {
    return savedTheme
  }

  return window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light'
}

export const Login = () => {
  const navigate = useNavigate()
  const [theme, setTheme] = useState<Theme>(getInitialTheme)
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  useEffect(() => {
    localStorage.setItem('theme', theme)
  }, [theme])

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setError('')
    setIsSubmitting(true)

    try {
      const response = await fetch('/api/users/login', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ email, password }),
      })

      const result = await response.json().catch(() => null) as
        | LoginResponse
        | ProblemDetails
        | null

      if (!response.ok) {
        const problem = result && 'detail' in result ? result.detail : undefined
        const title = result && 'title' in result ? result.title : undefined
        throw new Error(problem || title || 'Unable to sign in. Please check your credentials.')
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
      setError(
        requestError instanceof Error
          ? requestError.message
          : 'Unable to sign in. Please try again.',
      )
    } finally {
      setIsSubmitting(false)
    }
  }

  const isDark = theme === 'dark'

  return (
    <main
      className={`flex min-h-screen items-center justify-center px-4 py-10 text-left ${
        isDark ? 'bg-slate-950 text-slate-100' : 'bg-slate-100 text-slate-900'
      }`}
    >
      <section
        className={`w-full max-w-md rounded-2xl border p-8 shadow-xl sm:p-10 ${
          isDark
            ? 'border-slate-800 bg-slate-900 shadow-black/20'
            : 'border-slate-200 bg-white shadow-slate-900/5'
        }`}
      >
        <div className="mb-8 flex items-start justify-between gap-4">
          <div>
            <p
              className={`mb-2 text-sm font-semibold uppercase tracking-wider ${
                isDark ? 'text-indigo-400' : 'text-indigo-600'
              }`}
            >
              Student Registration
            </p>
            <h1 className={`text-3xl font-bold tracking-tight ${isDark ? 'text-white' : 'text-slate-900'}`}>
              Welcome back
            </h1>
            <p className={`mt-2 text-sm ${isDark ? 'text-slate-400' : 'text-slate-600'}`}>
              Sign in to continue to your portal.
            </p>
          </div>
          <button
            type="button"
            onClick={() => setTheme((current) => current === 'light' ? 'dark' : 'light')}
            aria-label={`Switch to ${theme === 'light' ? 'dark' : 'light'} mode`}
            className={`shrink-0 rounded-lg border px-3 py-2 text-sm font-medium transition focus-visible:outline-2 focus-visible:outline-offset-2 ${
              isDark
                ? 'border-slate-700 text-slate-200 hover:bg-slate-800 focus-visible:outline-indigo-400'
                : 'border-slate-300 text-slate-700 hover:bg-slate-100 focus-visible:outline-indigo-600'
            }`}
          >
            {theme === 'light' ? 'Dark mode' : 'Light mode'}
          </button>
        </div>

        <form onSubmit={handleSubmit} className="space-y-5">
          <div>
            <label
              htmlFor="email"
              className={`mb-1.5 block text-sm font-medium ${isDark ? 'text-slate-300' : 'text-slate-700'}`}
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
              className={`h-11 w-full rounded-lg border px-3 text-sm outline-none transition placeholder:text-slate-400 focus:ring-2 ${
                isDark
                  ? 'border-slate-700 bg-slate-950 text-slate-100 placeholder:text-slate-500 focus:border-indigo-400 focus:ring-indigo-400/20'
                  : 'border-slate-300 bg-white text-slate-900 focus:border-indigo-600 focus:ring-indigo-600/20'
              }`}
            />
          </div>

          <div>
            <label
              htmlFor="password"
              className={`mb-1.5 block text-sm font-medium ${isDark ? 'text-slate-300' : 'text-slate-700'}`}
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
              className={`h-11 w-full rounded-lg border px-3 text-sm outline-none transition placeholder:text-slate-400 focus:ring-2 ${
                isDark
                  ? 'border-slate-700 bg-slate-950 text-slate-100 placeholder:text-slate-500 focus:border-indigo-400 focus:ring-indigo-400/20'
                  : 'border-slate-300 bg-white text-slate-900 focus:border-indigo-600 focus:ring-indigo-600/20'
              }`}
            />
          </div>

          {error && (
            <p
              role="alert"
              className={`rounded-lg border px-3 py-2 text-sm ${
                isDark
                  ? 'border-red-900 bg-red-950/50 text-red-300'
                  : 'border-red-200 bg-red-50 text-red-700'
              }`}
            >
              {error}
            </p>
          )}

          <button
            type="submit"
            disabled={isSubmitting}
            className={`h-11 w-full rounded-lg px-4 text-sm font-semibold text-white transition focus-visible:outline-2 focus-visible:outline-offset-2 disabled:cursor-not-allowed disabled:opacity-60 ${
              isDark
                ? 'bg-indigo-500 hover:bg-indigo-400 focus-visible:outline-indigo-400'
                : 'bg-indigo-600 hover:bg-indigo-700 focus-visible:outline-indigo-600'
            }`}
          >
            {isSubmitting ? 'Signing in…' : 'Sign in'}
          </button>
        </form>
      </section>
    </main>
  )
}