using Exo.WebApi.Models;
using Exo.WebApi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using NuGet.Common;

namespace Exo.WebApi.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly UsuarioRepository _usuarioRepository;
        public UsuariosController(UsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        // get -> /api/usuarios
        [Authorize] //Lista, somente usuarios autorizados (no caso, logados com token)
        [HttpGet]
        public IActionResult Listar()
        {
            return Ok(_usuarioRepository.Listar());
        }

        //post -> /api/usuarios
        // [HttpPost]
        // public IActionResult Cadastrar(Usuario usuario)
        // {
        //     _usuarioRepository.Cadastrar(usuario);
        //     return StatusCode(201);
        // }

        // Novo post
        public IActionResult Post(Usuario usuario)
        {
            Usuario usuarioBuscado = _usuarioRepository.Login(usuario.Email, usuario.Senha);
            if (usuarioBuscado == null)
            {
                return NotFound("E-mail ou senha inválidos!");

            }
            // se o usuário for encontrado, segue a criação do token

            // define os dados que serão fornecidos no token - Payload.
            var claims = new[]
            {
                // armazena na claim o e-mail usuario autenticado.
                new Claim(JwtRegisteredClaimNames.Email, usuarioBuscado.Email),

                // armazena na claim o id do usuario autenticado.
                new Claim(JwtRegisteredClaimNames.Jti, usuarioBuscado.Id.ToString()),
            };

            // define a chave de acesso ao token.
            var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes("exoapi-chave-autenticacao-segura-com-mais-de-32-chars"));

            // define as credenciais do token.
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            //gera o token.
            var token = new JwtSecurityToken(
                issuer: "exoapi.webapi", // emissor do token
                audience: "exoapi.webapi", // destinatario do token.
                claims: claims, // dados definidos acima.
                expires: DateTime.Now.AddMinutes(30), // tempo de expiracao.
                signingCredentials: creds // credenciais do token.
            );

            // retorna ok com o token.
            return Ok(
                new { token = new JwtSecurityTokenHandler().WriteToken(token)}
            );
        }
        // FIM DO NOVO CÓDIGO POST PARA AUXILIAR O MÉTODO DE LOGIN.

        //get -> /api/usuarios/{id}
        [HttpGet("{id}")] // faz a busca pelo ID.
        public IActionResult BuscaPorId(int id)
        {
            Usuario usuario = _usuarioRepository.BuscaPorId(id);
            if (usuario == null)
            {
                return NotFound();
            }
            return Ok(usuario);
        }

        //put -> /api/usuarios/{id}
        // atualiza
        [Authorize] //atualiza, somente usuarios autorizados (no caso, logados com token)
        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Usuario usuario)
        {
            _usuarioRepository.Atualizar(id, usuario);
            Console.WriteLine("Usuário Atualizado com sucesso!");
            return StatusCode(204);
        }

        // delete -> /api/usuarios/{id}
        [Authorize] //deleta, somente usuarios autorizados (no caso, logados com token)
        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            try
            {
                _usuarioRepository.Deletar(id);
                Console.WriteLine("Usuario removido!");
                return StatusCode(204);
            }
            catch (Exception e)
            {
                return BadRequest();
            }
        }
    }
}