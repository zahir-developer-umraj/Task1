using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task1.DBContextClass;
using Task1.Model;

namespace Task1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;

        public EnrollmentController(ApplicationDBContext dBContext)
        {
            _dbContext = dBContext;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> saveEnrollment(Enrollment model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "All Fields Are Required"
                    });
                }

                await _dbContext.tbl_enrollment.AddAsync(model);
                await _dbContext.SaveChangesAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = "Successfully Saved"
                });
            }
            catch (Exception exp)
            {
                return StatusCode(500, new
                {
                    Status = "Fail",
                    Result = exp.Message
                });
            }
        }

        [HttpGet("List")]
        public async Task<IActionResult> enrollmentList()
        {
            try
            {
                var data = await _dbContext.tbl_enrollment
                    .Include(e => e.Student)
                    .Include(e => e.Course)
                    .Select(e => new
                    {
                        e.Id,
                        e.EnrollmentDate,
                        e.Grade,
                        e.StudentId,
                        StudentName = e.Student != null ? e.Student.Name : "",
                        e.CourseId,
                        CourseName = e.Course != null ? e.Course.Name : ""
                    })
                    .ToListAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = data
                });
            }
            catch (Exception exp)
            {
                return StatusCode(500, new
                {
                    Status = "Fail",
                    Result = exp.Message
                });
            }
        }

        [HttpGet("Detail/{id}")]
        public async Task<IActionResult> detailEnrollment(int id)
        {
            try
            {
                var existData = await _dbContext.tbl_enrollment
                    .Include(e => e.Student)
                    .Include(e => e.Course)
                    .FirstOrDefaultAsync(e => e.Id == id);

                if (existData != null)
                {
                    return Ok(new
                    {
                        Status = "OK",
                        Result = existData
                    });
                }
                else
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Not Exist"
                    });
                }
            }
            catch (Exception exp)
            {
                return StatusCode(500, new
                {
                    Status = "Fail",
                    Result = exp.Message
                });
            }
        }

        [HttpDelete("Remove/{id}")]
        public async Task<IActionResult> deleteEnrollment(int id)
        {
            try
            {
                var existData = await _dbContext.tbl_enrollment.FindAsync(id);

                if (existData != null)
                {
                    _dbContext.tbl_enrollment.Remove(existData);
                    await _dbContext.SaveChangesAsync();

                    return Ok(new
                    {
                        Status = "OK",
                        Result = "Successfully Removed"
                    });
                }
                else
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Not Exist"
                    });
                }
            }
            catch (Exception exp)
            {
                return StatusCode(500, new
                {
                    Status = "Fail",
                    Result = exp.Message
                });
            }
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> updateEnrollment(int id, Enrollment model)
        {
            try
            {
                var existData = await _dbContext.tbl_enrollment.FindAsync(id);

                if (existData != null)
                {
                    existData.EnrollmentDate = model.EnrollmentDate;
                    existData.Grade = model.Grade;
                    existData.StudentId = model.StudentId;
                    existData.CourseId = model.CourseId;

                    _dbContext.tbl_enrollment.Update(existData);
                    await _dbContext.SaveChangesAsync();

                    return Ok(new
                    {
                        Status = "OK",
                        Result = "Successfully Updated"
                    });
                }
                else
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Not Found"
                    });
                }
            }
            catch (Exception exp)
            {
                return StatusCode(500, new
                {
                    Status = "Fail",
                    Result = exp.Message
                });
            }
        }

        [HttpGet("Students/MultipleCourses")]
        public async Task<IActionResult> GetStudentsEnrolledInMultipleCourses()
        {
            try
            {
                var data = await _dbContext.tbl_enrollment
                    .Include(e => e.Student)
                    .Include(e => e.Course)
                    .GroupBy(e => new
                    {
                        e.StudentId,
                        e.Student.Name,
                        e.Student.Email,
                        e.Student.Department
                    })
                    .Where(g => g.Count() > 1)
                    .Select(g => new
                    {
                        StudentId = g.Key.StudentId,
                        StudentName = g.Key.Name,
                        Email = g.Key.Email,
                        Department = g.Key.Department,
                        TotalCourses = g.Count(),
                        Courses = g.Select(x => new
                        {
                            x.Course.Id,
                            x.Course.Name,
                            x.Course.Credits
                        }).ToList()
                    })
                    .ToListAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = data
                });
            }
            catch (Exception exp)
            {
                return StatusCode(500, new
                {
                    Status = "Fail",
                    Result = exp.Message
                });
            }
        }

        [HttpGet("Students/NotEnrolled")]
        public async Task<IActionResult> GetStudentsNotEnrolledInAnyCourse()
        {
            try
            {
                var data = await _dbContext.tbl_student
                    .Where(s => !_dbContext.tbl_enrollment
                        .Any(e => e.StudentId == s.Id))
                    .Select(s => new
                    {
                        s.Id,
                        s.Name,
                        s.Email,
                        s.Department
                    })
                    .ToListAsync();

                return Ok(new
                {
                    Status = "OK",
                    TotalStudents = data.Count,
                    Result = data
                });
            }
            catch (Exception exp)
            {
                return StatusCode(500, new
                {
                    Status = "Fail",
                    Result = exp.Message
                });
            }
        }


    }
}
