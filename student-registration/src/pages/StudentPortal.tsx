


import { useEffect, useState } from 'react'
import { CourseCard } from '../components/CourseCard'
import { getCoursesByUserId } from '../services/coursesService'
import type { Course } from '../types/Course'

export const StudentPortal = () => {
  const userId = 1
  const [courses, setCourses] = useState<Course[]>([])
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    let isActive = true

    getCoursesByUserId(userId)
      .then((loadedCourses) => {
        if (isActive) {
          setCourses(loadedCourses)
        }
      })
      .catch((requestError: unknown) => {
        const message =
          requestError instanceof Error ? requestError.message : 'An unexpected error occurred.'
        console.error('Failed to load courses:', requestError)
        if (isActive) {
          setError(message)
        }
      })
      .finally(() => {
        if (isActive) {
          setIsLoading(false)
        }
      })

    return () => {
      isActive = false
    }
  }, [userId])

  return (
    <main className="mx-auto w-full max-w-7xl px-4 py-8 text-left sm:px-6 lg:px-8">
      <header className="mb-8">
        <h1 className="mb-2 text-3xl font-bold text-slate-900 dark:text-white">
          Student Portal
        </h1>
        <p className="text-slate-600 dark:text-slate-300">Browse available courses.</p>
      </header>

      {isLoading && (
        <p className="text-slate-600 dark:text-slate-300" role="status">
          Loading courses...
        </p>
      )}
      {error && <p className="text-red-700 dark:text-red-400" role="alert">{error}</p>}
      {!isLoading && !error && courses.length === 0 && (
        <p className="text-slate-600 dark:text-slate-300">No courses found.</p>
      )}
      {!isLoading && !error && courses.length > 0 && (
        <div className="grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">
          {courses.map((course, index) => (
            <CourseCard
              key={`${course.id}-${course.year}-${course.semester}-${course.startDate ?? 'undated'}-${index}`}
              course={course}
            />
          ))}
        </div>
      )}
    </main>
  )
};

export default StudentPortal;