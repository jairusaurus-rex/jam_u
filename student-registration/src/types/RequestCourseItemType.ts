import type { CoursePrerequisiteType } from "./CoursePrerequisiteType"
import type { StudentCourseHistoryType } from "./StudentCourseHistoryType"

export type RequestCourseItemType = {
  studentCourseId: number
  offeringId: number
  courseId: number
  studentId: number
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
