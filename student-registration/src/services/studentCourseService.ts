import type { RequestCourseItemType } from "../types/RequestCourseItemType"

export type StudentCourseRequest = {
  studentId: number
  courseOfferedId: number
}
export type AdminCourseRequest = {
  studentId: number
  courseOfferedId: number
  adminId: number
  statusId: number
}

export type StudentCourseRequestResult = {
  success: boolean
  message: string
}

export const getCourseRequests = async (): Promise<RequestCourseItemType[]> => {
  const response = await fetch(`/api/studentcourse/requested`)

  if (!response.ok) {
    throw new Error(`Unable to retrieve course requests (HTTP ${response.status}).`)
  }

  const courses: RequestCourseItemType[] = await response.json()
  console.log(`Course requests:`, courses)
  return courses
}

export const requestStudentCourse = async ({
  studentId,
  courseOfferedId: courseId,
}: StudentCourseRequest): Promise<StudentCourseRequestResult> => {
  const response = await fetch('/api/studentcourse/request', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ studentId, courseId }),
  })

  const result = await response.json().catch(() => null) as
    | StudentCourseRequestResult
    | { detail?: string; title?: string }
    | null

  if (!response.ok) {
    const detail = result && 'detail' in result ? result.detail : undefined
    throw new Error(detail || `Unable to request course (HTTP ${response.status}).`)
  }

  return result as StudentCourseRequestResult
}

export const dropStudentCourse = async ({
  studentId,
  courseOfferedId: courseId,
}: StudentCourseRequest): Promise<StudentCourseRequestResult> => {
  const response = await fetch('/api/studentcourse/drop', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ studentId, courseId }),
  })

  const result = await response.json().catch(() => null) as
    | StudentCourseRequestResult
    | { detail?: string; title?: string }
    | null

  if (!response.ok) {
    const detail = result && 'detail' in result ? result.detail : undefined
    throw new Error(detail || `Unable to request course (HTTP ${response.status}).`)
  }

  return result as StudentCourseRequestResult
}
export const adminOverrideStudentCourse = async ({
  studentId,
  courseOfferedId,
  adminId,
  statusId,
}: AdminCourseRequest): Promise<StudentCourseRequestResult> => {
  const response = await fetch('/api/studentcourse/adminOverride', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ studentId, courseOfferedId, adminId, statusId }),
  })

  const result = await response.json().catch(() => null) as
    | StudentCourseRequestResult
    | { detail?: string; title?: string }
    | null

  if (!response.ok) {
    const detail = result && 'detail' in result ? result.detail : undefined
    throw new Error(detail || `Unable to request course (HTTP ${response.status}).`)
  }

  return result as StudentCourseRequestResult
}
