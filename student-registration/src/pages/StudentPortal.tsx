


import { useEffect, useState } from 'react'
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome'
import { faMagnifyingGlass } from '@fortawesome/free-solid-svg-icons'
import { CourseCard } from '../components/CourseCard'
import { getCoursesByUserId } from '../services/coursesService'
import type { Course } from '../types/Course'

export const StudentPortal = () => {
  const userId = 1
  const [courses, setCourses] = useState<Course[]>([])
  const [semesters, setSemesters] = useState<string[]>([])
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    let isActive = true

    getCoursesByUserId(userId)
      .then((loadedCourses) => {
        if (isActive) {
          setCourses(loadedCourses)
          setSemesters((currentSemesters) => {
            if (currentSemesters.length > 0) {
              return currentSemesters
            }

            const courseSemesters = new Set(
              loadedCourses.map((course) => `${course.semester} ${course.year}`),
            )
            return ['All', ...courseSemesters]
          })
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
      <header className="mb-4">
        <h1 className="mb-2 text-2xl font-bold text-slate-900 dark:text-white">
          Student Portal
        </h1>
      </header>

      <section
        aria-label="Course filters"
        className="m-2 gap-2 grid grid-cols-1 gap-4sm:grid-cols-2 lg:grid-cols-[1.1fr_1.3fr_1fr_1.6fr]"
      >
        <div>
          <label
            htmlFor="course-list"
            className="mb-1.5 block text-sm font-medium text-slate-700 dark:text-slate-300"
          >
            List
          </label>
          <select
            id="course-list"
            defaultValue="available"
            className="h-11 w-full rounded-lg border border-slate-300 bg-white px-3 text-sm text-slate-900 outline-none transition focus:border-green-600 focus:ring-2 focus:ring-green-600/20 dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100 dark:focus:border-green-500 dark:focus:ring-green-500/20"
          >
            <option value="available">Available courses</option>
            <option value="my-stuff">My stuff</option>
          </select>
        </div>

        <div>
          <label
            htmlFor="course-semester"
            className="mb-1.5 block text-sm font-medium text-slate-700 dark:text-slate-300"
          >
            Semester
          </label>
          <select
            id="course-semester"
            defaultValue="All"
            className="h-11 w-full rounded-lg border border-slate-300 bg-white px-3 text-sm text-slate-900 outline-none transition focus:border-green-600 focus:ring-2 focus:ring-green-600/20 dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100 dark:focus:border-green-500 dark:focus:ring-green-500/20"
          >
            {semesters.map((semester) => (
              <option key={semester} value={semester}>
                {semester}
              </option>
            ))}
          </select>
        </div>

        <div>
          <label
            htmlFor="course-sort"
            className="mb-1.5 block text-sm font-medium text-slate-700 dark:text-slate-300"
          >
            Sort by
          </label>
          <select
            id="course-sort"
            defaultValue="name"
            className="h-11 w-full rounded-lg border border-slate-300 bg-white px-3 text-sm text-slate-900 outline-none transition focus:border-green-600 focus:ring-2 focus:ring-green-600/20 dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100 dark:focus:border-green-500 dark:focus:ring-green-500/20"
          >
            <option value="name">Name</option>
            <option value="department">Department</option>
            <option value="semester">Semester</option>
          </select>
        </div>

        <div>
          <label
            htmlFor="course-search"
            className="mb-1.5 block text-sm font-medium text-slate-700 dark:text-slate-300"
          >
            Search
          </label>
          <div className="relative">
            <FontAwesomeIcon
              icon={faMagnifyingGlass}
              aria-hidden="true"
              className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
            />
            <input
              id="course-search"
              type="search"
              placeholder="Search courses..."
              className="h-11 w-full rounded-lg border border-slate-300 bg-white py-2 pl-10 pr-3 text-sm text-slate-900 outline-none transition placeholder:text-slate-400 focus:border-green-600 focus:ring-2 focus:ring-green-600/20 dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100 dark:placeholder:text-slate-500 dark:focus:border-green-500 dark:focus:ring-green-500/20"
            />
          </div>
        </div>
      </section>
            <hr></hr>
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
        <div className="mt-2 grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-3">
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