export type StudentCourseRequest = {
  studentId: number
  courseId: number
}

export type StudentCourseRequestResult = {
  success: boolean
  message: string
}

export const requestStudentCourse = async ({
  studentId,
  courseId,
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
  courseId,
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
