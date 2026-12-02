using Microsoft.AspNetCore.Mvc;
using ClinicaOdonto.Models; // Ajuste se o namespace dos seus modelos for diferente
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace ClinicaOdonto.Controllers
{
    public class LoginController : Controller
    {
        private readonly DbClinicaContext _context;

        public LoginController(DbClinicaContext context)
        {
            _context = context;
        }

        // GET: /Login
        public IActionResult Index()
        {
            return View();
        }

        // POST: /Login
        [HttpPost]
        public async Task<IActionResult> Index(string login, string senha)
        {
            // Busca o usuário no banco de dados (ajuste os nomes das propriedades Login e Senha se necessário)
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Email == login && u.Senha == senha);

            if (usuario != null)
            {
                // Cria as credenciais do usuário logado
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, usuario.Email)
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                // Efetua o login salvando o cookie de autenticação
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                // Redireciona para a página principal após login
                return RedirectToAction("Index", "Home");
            }

            // Se for inválido, exibe mensagem de erro
            ViewBag.Erro = "Usuário ou senha inválidos.";
            return View();
        }

        // GET: /Login/Sair
        public async Task<IActionResult> Sair()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Login");
        }
    }
}