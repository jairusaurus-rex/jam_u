import type { RequestCourseItemType } from "../types/RequestCourseItemType"

export type StudentCourseRequest = {
  courseOfferedId: number
}
export type AdminCourseRequest = {
  studentId: number
  courseOfferedId: number
  statusId: number
}

export type StudentCourseRequestResult = {
  success: boolean
  message: string
}

export const getCourseRequests = async (): Promise<RequestCourseItemType[]> => {
  const accessToken = sessionStorage.getItem('accessToken')
  const response = await fetch(`/api/studentcourse/requested`, {
    headers: accessToken ? { Authorization: `Bearer ${accessToken}` } : undefined,
  })
  if (!response.ok) {
    throw new Error(`Unable to retrieve course requests (HTTP ${response.status}).`)
  }

  const courses: RequestCourseItemType[] = await response.json()
  console.log(`Course requests:`, courses)
  return courses
}

export const requestStudentCourse = async ({
  courseOfferedId,
}: StudentCourseRequest): Promise<StudentCourseRequestResult> => {
  const accessToken = sessionStorage.getItem('accessToken')
  const response = await fetch('/api/studentcourse/request', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      ...(accessToken ? { Authorization: `Bearer ${accessToken}` } : {}),
    },
    body: JSON.stringify({ courseOfferedId }),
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
  courseOfferedId,
}: StudentCourseRequest): Promise<StudentCourseRequestResult> => {
  const accessToken = sessionStorage.getItem('accessToken')
  const response = await fetch('/api/studentcourse/drop', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      ...(accessToken ? { Authorization: `Bearer ${accessToken}` } : {}),
    },
    body: JSON.stringify({ courseOfferedId }),
  })

  const result = await response.json().catch(() => null) as
    | StudentCourseRequestResult
    | { detail?: string; title?: string }
    | null

  if (!response.ok) {
    const detail = result && 'detail' in result ? result.detail : undefined
    throw new Error(detail || `Unable to drop course (HTTP ${response.status}).`)
  }

  return result as StudentCourseRequestResult
}
export const adminOverrideStudentCourse = async ({
  studentId,
  courseOfferedId,
  statusId,
}: AdminCourseRequest): Promise<StudentCourseRequestResult> => {
  const accessToken = sessionStorage.getItem('accessToken')
  const response = await fetch('/api/studentcourse/adminOverride', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      ...(accessToken ? { Authorization: `Bearer ${accessToken}` } : {}),
    },
    body: JSON.stringify({ studentId, courseOfferedId, statusId }),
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
