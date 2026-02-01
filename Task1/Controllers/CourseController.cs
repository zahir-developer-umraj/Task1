using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task1.DBContextClass;
using Task1.Model;

namespace Task1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;

        public CourseController(ApplicationDBContext dBContext)
        {
            _dbContext = dBContext;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> saveCourse(Course model)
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

                await _dbContext.tbl_course.AddAsync(model);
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
        public async Task<IActionResult> courseList()
        {
            try
            {
                var data = await _dbContext.tbl_course
                    .Include(c => c.Instructor)
                    .Select(c => new
                    {
                        c.Id,
                        c.Name,
                        c.Credits,
                        c.InstructorId,
                        InstructorName = c.Instructor != null ? c.Instructor.Name : ""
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
        public async Task<IActionResult> detailCourse(int id)
        {
            try
            {
                var existData = await _dbContext.tbl_course
                    .Include(c => c.Instructor)
                    .FirstOrDefaultAsync(c => c.Id == id);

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
        public async Task<IActionResult> deleteCourse(int id)
        {
            try
            {
                var existData = await _dbContext.tbl_course.FindAsync(id);

                if (existData != null)
                {
                    _dbContext.tbl_course.Remove(existData);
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
        public async Task<IActionResult> updateCourse(int id, Course model)
        {
            try
            {
                var existData = await _dbContext.tbl_course.FindAsync(id);

                if (existData != null)
                {
                    existData.Name = model.Name;
                    existData.Credits = model.Credits;
                    existData.InstructorId = model.InstructorId;

                    _dbContext.tbl_course.Update(existData);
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

        [HttpGet("StudentDetails")]
        public async Task<IActionResult> GetStudentsPerCourse()
        {
            try
            {
                var data = await _dbContext.tbl_course
                    .Select(c => new
                    {
                        CourseId = c.Id,
                        CourseName = c.Name,
                        TotalStudents = _dbContext.tbl_enrollment
                            .Count(e => e.CourseId == c.Id),

                        Students = _dbContext.tbl_enrollment
                            .Where(e => e.CourseId == c.Id)
                            .Select(e => new
                            {
                                e.Student.Id,
                                e.Student.Name,
                                e.Student.Email,
                                e.Student.Department
                            })
                            .ToList()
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


    }
}
