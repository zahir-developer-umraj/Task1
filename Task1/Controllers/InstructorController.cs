using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task1.DBContextClass;
using Task1.Model;

namespace Task1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstructorController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;

        public InstructorController(ApplicationDBContext dBContext)
        {
            _dbContext = dBContext;
        }
        [HttpPost("Save")]
        public async Task<IActionResult> saveInstructor(Instructor model)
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

                await _dbContext.tbl_instructor.AddAsync(model);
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
        public async Task<IActionResult> instructorList()
        {
            try
            {
                var data = await _dbContext.tbl_instructor
                    .Select(o => new
                    {
                        o.InstructorId,
                        o.Name,
                        o.Department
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
        public async Task<IActionResult> detailInstructor(int id)
        {
            try
            {
                var existData = await _dbContext.tbl_instructor.FindAsync(id);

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
        public async Task<IActionResult> deleteInstructor(int id)
        {
            try
            {
                var existData = await _dbContext.tbl_instructor.FindAsync(id);

                if (existData != null)
                {
                    _dbContext.tbl_instructor.Remove(existData);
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
        public async Task<IActionResult> updateInstructor(int id, Instructor model)
        {
            try
            {
                var existData = await _dbContext.tbl_instructor.FindAsync(id);

                if (existData != null)
                {
                    existData.Name = model.Name;
                    existData.Department = model.Department;

                    _dbContext.tbl_instructor.Update(existData);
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
    }
}
