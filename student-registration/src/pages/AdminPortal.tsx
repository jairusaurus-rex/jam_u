import { useEffect, useRef, useState } from 'react'
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome'
import { faMagnifyingGlass } from '@fortawesome/free-solid-svg-icons'
import { LoadingOverlay } from '../components/LoadingOverlay'
import { ConfirmationModal } from '../components/ConfirmationModal'
import { MessageModal } from '../components/MessageModal'
import { RequestCourseCard } from '../components/RequestCourseCard'
import { adminOverrideStudentCourse, getCourseRequests } from '../services/studentCourseService'
import type { RequestCourseItemType } from '../types/RequestCourseItemType'
import { registrationStatusCodesENUM, registrationStatusesENUM } from '../types/Enum'
import PapeHeader from '../components/PageHearder'

const registrationStatusLabels: Record<number, string> = {
  [registrationStatusCodesENUM.REQUESTED]: registrationStatusesENUM.REQUESTED,
  [registrationStatusCodesENUM.REJECTED]: registrationStatusesENUM.REJECTED,
  [registrationStatusCodesENUM.ACCEPTED]: registrationStatusesENUM.ACCEPTED,
  [registrationStatusCodesENUM.PASSED]: registrationStatusesENUM.PASSED,
  [registrationStatusCodesENUM.DROPPED]: registrationStatusesENUM.DROPPED,
}

export const AdminPortal = () => {
  const [requests, setRequests] = useState<RequestCourseItemType[]>([])
  const [filteredRequests, setFilteredRequests] = useState<RequestCourseItemType[]>([])
  const [searchString, setSearchString] = useState('')
  const [isLoading, setIsLoading] = useState(true)
  const [modalMessage, setModalMessage] = useState<{ title: string; message: string, isSuccess: boolean } | null>(null)
  const [pendingConfirmation, setPendingConfirmation] = useState<{
    title: string
    message: string
    onConfirm: () => void
  } | null>(null)
  const initialLoadRef = useRef<Promise<RequestCourseItemType[]> | null>(null)

  useEffect(() => {
    let isActive = true

    initialLoadRef.current ??= getCourseRequests()
    initialLoadRef.current
      .then((loadedRequests) => {
        if (isActive) {
          setRequests(loadedRequests)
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
    
    const searchTerm = searchString.trim().toLowerCase()
    const filteredCourses = requests.filter((request) => {
      const matchesSearch =
        !searchTerm ||
        [
          request.courseName,
          request.courseNumber,
          request.department,
          request.semester,
          request.studentFirstName,
          request.studentLastName,
          String(request.year),
        ].some((value) => value.toLowerCase().includes(searchTerm))
      if (!matchesSearch) return false

      return true
    })
    setFilteredRequests(filteredCourses)

  }, [requests, searchString])

  const executeOverride = async (courseOfferedId: number, studentId: number, statusId: number) => {
    if (isLoading) return
    
    setIsLoading(true)
    setModalMessage(null)

    try {
      const result = await adminOverrideStudentCourse({ studentId: studentId, courseOfferedId: courseOfferedId, statusId: statusId})
      const attemptedStatus = registrationStatusLabels[statusId] ?? `Unknown status (${statusId})`
      setModalMessage({
        title: 'Course Request',
        message: `Attempted status: ${attemptedStatus}. ${result.message}`,
        isSuccess: result.success,
      })

      try {
        const refreshedRequests = await getCourseRequests()
        setRequests(refreshedRequests)
      } catch (refreshError: unknown) {
        const message =
          refreshError instanceof Error
            ? refreshError.message
            : 'Unable to refresh the course requests.'
        console.error('Failed to refresh course requests:', refreshError)
        setModalMessage({ title: 'Course Request Updated', message: `The request was updated, but the list could not be refreshed. ${message}`, isSuccess: false })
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

  const handleOverride = (courseOfferedId: number, studentId: number, statusId: number) => {
    const attemptedStatus = registrationStatusLabels[statusId] ?? `Unknown status (${statusId})`
    setPendingConfirmation({
      title: 'Confirm Course Request Update',
      message: `Are you sure you want to mark this course request as ${attemptedStatus.toLowerCase()}?`,
      onConfirm: () => { void executeOverride(courseOfferedId, studentId, statusId) },
    })
  }

  return (
    <>
    <LoadingOverlay isLoading={isLoading} />
    <PapeHeader title="Admin Portal" />
    <main className="mx-auto w-full max-w-7xl px-4 py-8 text-left sm:px-6 lg:px-8">
      <section
        aria-label="Course filters"
        className="m-2 gap-2 grid grid-cols-1 gap-4"
      >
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
              value={searchString}
              onChange={(event) =>
                setSearchString(event.target.value)
              }
              placeholder="Search courses..."
              className="h-11 w-full rounded-lg border border-slate-300 bg-white py-2 pl-10 pr-3 text-sm text-slate-900 outline-none transition placeholder:text-slate-400 focus:border-green-600 focus:ring-2 focus:ring-green-600/20 dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100 dark:placeholder:text-slate-500 dark:focus:border-green-500 dark:focus:ring-green-500/20"
            />
          </div>
        </div>
      </section>
            <hr></hr>
      {!isLoading  && filteredRequests.length === 0 && (
        <p className="text-slate-600 dark:text-slate-300">No requests found.</p>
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
      { filteredRequests.length > 0 && (
        <div className="mt-2 grid grid-cols-1 gap-5 sm:grid-cols-2 ">
          {filteredRequests.map((request) => (
            <RequestCourseCard
              key={request.studentCourseId}
              request={request}
              adminOverride={handleOverride}
            />
          ))}
        </div>
      )}
    </main>
    </>
  )
};

export default AdminPortal;