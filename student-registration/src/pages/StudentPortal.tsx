


import { useEffect, useState } from 'react'
import { getCoursesByUserId } from '../services/coursesService'

export const StudentPortal = () => {
  const userId = 1
  const [error, setError] = useState('')

  useEffect(() => {
    getCoursesByUserId(userId).catch((requestError: unknown) => {
      const message =
        requestError instanceof Error ? requestError.message : 'An unexpected error occurred.'
      console.error('Failed to load courses:', requestError)
      setError(message)
    })
  }, [userId])

  return (
    <div>
      <h1>Student Portal</h1>
      {error && <p role="alert">{error}</p>}
    </div>
  );
};

export default StudentPortal;