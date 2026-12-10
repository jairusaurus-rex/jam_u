export interface CoursePrerequisite {
  id: number
  name: string
  courseNumber: string
}

export interface Course {
  id: number
  name: string
  courseNumber: string
  department: string
  semester: string
  description: string
  year: number
  status: string
  prerequisites: CoursePrerequisite[]
}
