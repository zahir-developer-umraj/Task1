using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task1.DBContextClass;
using Task1.Model;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;

        public StudentController(ApplicationDBContext dBContext)
        {
            _dbContext = dBContext;
        }
        [HttpPost("Save")]
        public async Task<IActionResult> saveStudent(Student model) 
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

                var data = await _dbContext.tbl_student.ToListAsync();

                List<string> errors = new List<string>();

                if (data.Any(o=> o.Email == model.Email))
                {
                    errors.Add("Email IS Already Exist");
                }

                if (errors.Count == 0)
                {
                    await _dbContext.tbl_student.AddAsync(model);
                    await _dbContext.SaveChangesAsync();

                    return Ok(new
                    {
                        Status = "OK",
                        Result = "Successfully Saved"
                    });
                }
                else
                {
                    return Conflict(new
                    {
                        Status = "Fail",
                        Result = errors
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

        [HttpGet("List")]

        public async Task<IActionResult> studentList()
        {
            try
            {
                var Data = await _dbContext.tbl_student.Select(o=> new
                {
                    o.Name,
                    o.Email,
                    o.Department                           
                }).ToListAsync();
                return Ok(new
                {
                    Status = "OK", 
                    Result = Data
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

        public async Task<IActionResult> detailStudent(int id)
        {
            try
            {
                var existData = await _dbContext.tbl_student.FindAsync(id);
                if(existData != null)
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

        public async Task<IActionResult> deleteStudent(int id)
        {
            try
            {
                var existData = await _dbContext.tbl_student.FindAsync(id);
                if (existData != null)
                {
                    _dbContext.tbl_student.Remove(existData);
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

        public async Task<IActionResult> updateStudent(int id, Student model)
        {
            try
            {
                var ExistData = await _dbContext.tbl_student.FindAsync(id);

                if(ExistData != null)
                {
                    ExistData.Name = model.Name;
                    ExistData.Email = model.Email;
                    ExistData.Department = model.Department;

                    _dbContext.tbl_student.Update(ExistData);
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
