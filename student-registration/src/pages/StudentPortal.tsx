


import { useEffect, useRef, useState } from 'react'
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome'
import { faMagnifyingGlass } from '@fortawesome/free-solid-svg-icons'
import { CourseCard } from '../components/CourseCard'
import { ConfirmationModal } from '../components/ConfirmationModal'
import { LoadingOverlay } from '../components/LoadingOverlay'
import { MessageModal } from '../components/MessageModal'
import { getCoursesByUserId } from '../services/coursesService'
import { dropStudentCourse, requestStudentCourse } from '../services/studentCourseService'
import { registrationStatusCodesENUM, registrationStatusesENUM } from '../types/Enum'
import type { CourseItemType } from '../types/CourseItemType'
import type { CourseFilters } from '../types/CourseFilters'
import PapeHeader from '../components/PageHearder'

export const StudentPortal = () => {
  const [courses, setCourses] = useState<CourseItemType[]>([])
  const [semesters, setSemesters] = useState<string[]>([])
  const [filteredCourses, setFilteredCourses] = useState<CourseItemType[]>([])
  const [filters, setFilters] = useState<CourseFilters>({
    list: 'available',
    semester: 'All',
    sort: 'semester',
    search: '',
  })
  const [isLoading, setIsLoading] = useState(true)
  const [overRideButtonHidden, setOverRideButtonHidden] = useState(false)
  const [modalMessage, setModalMessage] = useState<{ title: string; message: string, isSuccess: boolean } | null>(null)
  const [pendingConfirmation, setPendingConfirmation] = useState<{
    title: string
    message: string
    onConfirm: () => void
  } | null>(null)
  const initialLoadRef = useRef<Promise<CourseItemType[]> | null>(null)

  useEffect(() => {
    let isActive = true

    initialLoadRef.current ??= getCoursesByUserId()
    initialLoadRef.current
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
          setModalMessage({ title: 'Error', message, isSuccess: false })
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
  }, [])

  useEffect(() => {
    const today = new Date()
    today.setHours(0, 0, 0, 0)
    const searchTerm = filters.search.trim().toLowerCase()

    const filteredCourses = courses.filter((course) => {
      const matchesSemester =
        filters.semester === 'All' ||
        `${course.semester} ${course.year}` === filters.semester
      if (!matchesSemester) return false

      const matchesSearch =
        !searchTerm ||
        [
          course.name,
          course.courseNumber,
          course.department,
          course.semester,
          course.status,
          String(course.year),
        ].some((value) => value.toLowerCase().includes(searchTerm))
      if (!matchesSearch) return false

      if (filters.list === 'my-stuff') return course.statusId !== 0
      if (!course.startDate) return false

      const startDate = new Date(`${course.startDate}T00:00:00`)
      return !Number.isNaN(startDate.getTime()) && startDate > today
    })

    const descending = filters.sort.endsWith('-desc')
    const sortBy = filters.sort.replace(/-desc$/, '')

    filteredCourses.sort((a, b) => {
      let comparison = 0

      if (sortBy === 'name') {
        comparison = a.name.localeCompare(b.name)
      } else if (sortBy === 'course-number') {
        comparison = a.courseNumber.localeCompare(b.courseNumber)
      } else if (sortBy === 'department') {
        comparison = a.department.localeCompare(b.department)
      } else if (sortBy === 'semester') {
        if (!a.startDate) return b.startDate ? 1 : 0
        if (!b.startDate) return -1

        comparison =
          new Date(`${a.startDate}T00:00:00`).getTime() -
          new Date(`${b.startDate}T00:00:00`).getTime()
      }

      return descending ? -comparison : comparison
    })

    setFilteredCourses(filteredCourses)
  }, [courses, filters])

  const executeRequestCourse = async (id: number) => {
    if (isLoading) return

    setIsLoading(true)
    setModalMessage(null)

    try {
      const result = await requestStudentCourse({ courseOfferedId: id })

      if (!result.success) {
        setModalMessage({ title: 'Course Request Failed', message: result.message, isSuccess: false })
        return
      }

      try {
        setCourses(await getCoursesByUserId())
        setModalMessage({ title: 'Course Request', message: result.message, isSuccess: true })
      } catch (refreshError: unknown) {
        console.error('Failed to refresh courses after request:', refreshError)
        setModalMessage({
          title: 'Course Request Succeeded',
          message: `${result.message} The course list could not be refreshed. Reload the page to see the updated statuses.`,
          isSuccess: false,
        })
      }
    } catch (requestError: unknown) {
      const message =
        requestError instanceof Error
          ? requestError.message
          : 'Unable to request this course.'
      console.error('Failed to request course:', requestError)
      setModalMessage({ title: 'Course Request Failed', message, isSuccess: false })
    } finally {
      setIsLoading(false)
    }
  }

  const handleRequestCourse = (id: number) => {
    setPendingConfirmation({
      title: 'Confirm Course Request',
      message: 'Are you sure you want to request this course?',
      onConfirm: () => { void executeRequestCourse(id) },
    })
  }

  const executeDropCourse = async (id: number) => {
    if (isLoading) return

    setIsLoading(true)
    setModalMessage(null)

    try {
      const result = await dropStudentCourse({courseOfferedId: id })

      if (!result.success) {
        setModalMessage({ title: 'Course Drop Failed', message: result.message, isSuccess: false })
        return
      }

      try {
        setCourses(await getCoursesByUserId())
        setModalMessage({ title: 'Course Dropped', message: result.message, isSuccess: true })
      } catch (refreshError: unknown) {
        console.error('Failed to refresh courses after drop:', refreshError)
        setModalMessage({
          title: 'Course Drop Succeeded',
          message: `${result.message} The course list could not be refreshed. Reload the page to see the updated statuses.`,
          isSuccess: false,
        })
      }
    } catch (requestError: unknown) {
      const message =
        requestError instanceof Error
          ? requestError.message
          : 'Unable to request this course.'
      console.error('Failed to request course:', requestError)
      setModalMessage({ title: 'Course Request Failed', message, isSuccess: false })
    } finally {
      setIsLoading(false)
    }
  }

  const handleDropCourse = (id: number) => {
    setPendingConfirmation({
      title: 'Confirm Course Drop',
      message: 'Are you sure you want to drop this course?',
      onConfirm: () => { void executeDropCourse(id) },
    })
  }

  return (
    <>
    <LoadingOverlay isLoading={isLoading} />
    <PapeHeader title="Student Portal" />
    <main className="mx-auto w-full max-w-7xl px-4 py-8 text-left sm:px-6 lg:px-8">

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
            value={filters.list}
            onChange={(event) =>
              setFilters((current) => ({
                ...current,
                list: event.target.value as CourseFilters['list'],
              }))
            }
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
            value={filters.semester}
            onChange={(event) =>
              setFilters((current) => ({ ...current, semester: event.target.value }))
            }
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
            value={filters.sort}
            onChange={(event) =>
              setFilters((current) => ({
                ...current,
                sort: event.target.value as CourseFilters['sort'],
              }))
            }
            className="h-11 w-full rounded-lg border border-slate-300 bg-white px-3 text-sm text-slate-900 outline-none transition focus:border-green-600 focus:ring-2 focus:ring-green-600/20 dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100 dark:focus:border-green-500 dark:focus:ring-green-500/20"
          >
            <option value="semester">Semester</option>
            <option value="semester-desc">Semester Desc</option>
            <option value="name">Name</option>
            <option value="name-desc">Name Desc</option>
            <option value="course-number">Course Number</option>
            <option value="course-number-desc">Course Number Desc</option>
            <option value="department">Department</option>
            <option value="department-desc">Department Desc</option>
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
              value={filters.search}
              onChange={(event) =>
                setFilters((current) => ({ ...current, search: event.target.value }))
              }
              placeholder="Search courses..."
              className="h-11 w-full rounded-lg border border-slate-300 bg-white py-2 pl-10 pr-3 text-sm text-slate-900 outline-none transition placeholder:text-slate-400 focus:border-green-600 focus:ring-2 focus:ring-green-600/20 dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100 dark:placeholder:text-slate-500 dark:focus:border-green-500 dark:focus:ring-green-500/20"
            />
          </div>
        </div>
      </section>
            <hr></hr>
      {!isLoading  && filteredCourses.length === 0 && (
        <p className="text-slate-600 dark:text-slate-300">No courses found.</p>
      )}
      {modalMessage && (
        <MessageModal
          title={modalMessage.title}
          message={modalMessage.message}
          isSuccess={modalMessage.isSuccess}
          onClose={() => setModalMessage(null)}
        />
      )}
      {pendingConfirmation && (
        <ConfirmationModal
          title={pendingConfirmation.title}
          message={pendingConfirmation.message}
          onCancel={() => setPendingConfirmation(null)}
          onConfirm={() => {
            const confirmation = pendingConfirmation
            setPendingConfirmation(null)
            confirmation.onConfirm()
          }}
        />
      )}
      { filteredCourses.length > 0 && (
        <div className="mt-2 grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-3">
          {filteredCourses.map((filteredCourse, index) => (
            <CourseCard
              key={`${filteredCourse.offeringId}-${filteredCourse.year}-${filteredCourse.semester}-${filteredCourse.startDate ?? 'undated'}-${index}`}
              course={filteredCourse}
              overRideButtonHidden={overRideButtonHidden}
              requestCourse={handleRequestCourse}
              dropCourse={handleDropCourse}
            />
          ))}
        </div>
      )}
      <div className=' m-30 p-30'>

      </div>
      <input 
        className=' m-30'
        type="checkbox" 
        checked={overRideButtonHidden}
            onChange={() =>
              setOverRideButtonHidden(!overRideButtonHidden)
            }></input>
    </main>
    </>
  )
};

export default StudentPortal;