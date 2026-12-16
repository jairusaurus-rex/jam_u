export type CourseFilters = {
  list: 'available' | 'my-stuff'
  semester: string
  sort:
    | 'name'
    | 'name-desc'
    | 'course-number'
    | 'course-number-desc'
    | 'department'
    | 'department-desc'
    | 'semester'
    | 'semester-desc'
  search: string
}