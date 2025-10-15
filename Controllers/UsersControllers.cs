using Microsoft.AspNetCore.Mvc;
using UserAPI;

[ApiController]
[Route("api/[controller]")]

public class UsersControllers : ControllerBase
{
    private readonly IUserRepository _userRepository;

    public UsersControllers(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll() => Ok(_userRepository.GetAll());

    [HttpGet("{id}")]
    public ActionResult<User> GetById(int id)
    {
        var newUser = _userRepository.GetById(id);
        return newUser is null ? NotFound() : Ok(newUser);
    }

    [HttpPost]
    public ActionResult<User> Create(User user)
    {

        // _userRepository.Add(user);
        // return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);

        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _userRepository.Add(user);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        catch (Exception ex)
        {
            
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }



    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, User updatedUser)
    {
        var existingUser = _userRepository.GetById(id);
        if (existingUser is null)
        {
            return NotFound();
        }

        updatedUser.Id = id;
        _userRepository.Update(updatedUser);
        return NoContent();

    }

    [HttpDelete("{id}")]

    public IActionResult Delete(int id)
    {
        var existingUser = _userRepository.GetById(id);
        if (existingUser is null)
        {
            return NotFound();
        }

        _userRepository.Delete(id);
        return NoContent();
    }

}