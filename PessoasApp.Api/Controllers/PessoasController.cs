using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PessoasApp.Api.Contexts;
using PessoasApp.Api.Entities;

namespace PessoasApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PessoasController : ControllerBase
    {
        private readonly DataContext _dataContext = new DataContext();

        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] PessoaRequestDto dto)
        {
            var pessoa = new Pessoa { Nome = dto.nome, Email = dto.email };

            await _dataContext.AddAsync(pessoa);
            await _dataContext.SaveChangesAsync();

            return StatusCode(201, pessoa);
        }
    }

    public record PessoaRequestDto(
            string nome,
            string email
        );
}
