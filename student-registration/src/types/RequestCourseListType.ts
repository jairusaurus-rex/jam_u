import type { CoursePrerequisiteType } from "./CoursePrerequisiteType"
import type { StudentCourseHistoryType } from "./StudentCourseHistoryType"

export type RequestCourseListType = {
  studentCourseId: number
  offeringId: number
  courseId: number
  courseName: string
  courseNumber: string
  studentFirstName: string
  studentLastName: string
  department: string
  semester: string
  startDate: string
  year: number
  prerequisites: CoursePrerequisiteType[]
  studentCourseHistory: StudentCourseHistoryType[]
}
