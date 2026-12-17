using ApcefFutebolLivre.Models;
using ApcefFutebolLivre.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ApcefFutebolLivre.Controllers
{
    public class ContaController : Controller
    {
        private readonly CosmosDbService _cosmosService;
        private readonly PasswordHasher<Usuario> _passwordHasher;

        public ContaController(CosmosDbService cosmosService)
        {
            _cosmosService = cosmosService;
            _passwordHasher = new PasswordHasher<Usuario>();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string login, string senha, bool lembrarMe = false, string? returnUrl = null)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(senha))
            {
                ViewBag.Erro = "Informe o usuário e a senha.";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            var usuario = await _cosmosService.ObterUsuarioPorLoginAsync(login);
            if (usuario == null || !usuario.Ativo)
            {
                ViewBag.Erro = "Usuário não encontrado ou inativo.";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            var resultadoSenha = _passwordHasher.VerifyHashedPassword(usuario, usuario.SenhaHash, senha);
            if (resultadoSenha == PasswordVerificationResult.Failed)
            {
                ViewBag.Erro = "Senha incorreta. Tente novamente.";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            await AutenticarCookieAsync(usuario, lembrarMe);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Conta");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AcessoNegado()
        {
            return View();
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> MeuPerfil()
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(usuarioId)) return RedirectToAction("Login");

            var usuario = await _cosmosService.ObterUsuarioPorIdAsync(usuarioId);
            if (usuario == null) return RedirectToAction("Logout");

            var model = new MeuPerfilViewModel
            {
                UsuarioId = usuario.Id,
                AtletaId = usuario.AtletaId,
                Nome = usuario.Nome,
                Login = usuario.Login,
                Perfil = usuario.Perfil
            };

            if (!string.IsNullOrEmpty(usuario.AtletaId))
            {
                var atleta = await _cosmosService.GetAtletaByIdAsync(usuario.AtletaId);
                if (atleta != null)
                {
                    model.Nome = atleta.Nome;
                    model.Idade = atleta.Idade;
                    model.Posicao = atleta.Posicao;
                    model.FotoUrl = atleta.FotoUrl;
                }
            }

            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MeuPerfil(MeuPerfilViewModel model)
        {
            var usuarioIdLogado = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(usuarioIdLogado)) return RedirectToAction("Login");

            // Garante que o usuário só edita a própria conta (mesmo se manipular o HTML)
            var usuario = await _cosmosService.ObterUsuarioPorIdAsync(usuarioIdLogado);
            if (usuario == null) return RedirectToAction("Login");

            if (!ModelState.IsValid)
            {
                model.Login = usuario.Login;
                model.Perfil = usuario.Perfil;
                return View(model);
            }

            usuario.Nome = model.Nome.Trim();

            if (!string.IsNullOrWhiteSpace(model.NovaSenha))
            {
                usuario.SenhaHash = _passwordHasher.HashPassword(usuario, model.NovaSenha);
            }

            await _cosmosService.SalvarUsuarioAsync(usuario);

            // Sincroniza os dados esportivos no cadastro do Atleta vinculado
            if (!string.IsNullOrEmpty(usuario.AtletaId))
            {
                var atleta = await _cosmosService.GetAtletaByIdAsync(usuario.AtletaId);
                if (atleta != null)
                {
                    atleta.Nome = model.Nome.Trim();
                    atleta.Idade = model.Idade ?? atleta.Idade;
                    if (!string.IsNullOrWhiteSpace(model.Posicao))
                        atleta.Posicao = model.Posicao;
                    atleta.FotoUrl = model.FotoUrl;

                    await _cosmosService.AddOrUpdateAtletaAsync(atleta);
                }
            }

            // Atualiza o nome exibido na barra superior imediatamente
            await AutenticarCookieAsync(usuario, true);

            TempData["Sucesso"] = "Seus dados foram atualizados com sucesso!";
            return RedirectToAction(nameof(MeuPerfil));
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Coordenador,Comissao")]
        public async Task<IActionResult> GerenciarUsuarios()
        {
            var usuarios = await _cosmosService.ListarUsuariosAsync();
            ViewBag.Atletas = await _cosmosService.GetAtletasAsync();
            return View(usuarios);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Coordenador,Comissao")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CriarUsuario(string nome, string login, string senha, string perfil, string? atletaId)
        {
            // Apenas Admin pode criar outro Admin
            if (perfil == "Admin" && !User.IsInRole("Admin"))
                perfil = "Coordenador";

            var existente = await _cosmosService.ObterUsuarioPorLoginAsync(login);
            if (existente != null)
            {
                TempData["Erro"] = $"Já existe um usuário cadastrado com o login '{login}'.";
                return RedirectToAction(nameof(GerenciarUsuarios));
            }

            var novoUsuario = new Usuario
            {
                Nome = nome.Trim(),
                Login = login.Trim().ToLower(),
                Perfil = perfil,
                AtletaId = string.IsNullOrWhiteSpace(atletaId) ? null : atletaId,
                Ativo = true
            };
            novoUsuario.SenhaHash = _passwordHasher.HashPassword(novoUsuario, senha);

            await _cosmosService.SalvarUsuarioAsync(novoUsuario);
            TempData["Sucesso"] = $"Acesso criado para {novoUsuario.Nome} ({novoUsuario.Perfil})!";
            return RedirectToAction(nameof(GerenciarUsuarios));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Coordenador,Comissao")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExcluirUsuario(string id)
        {
            var alvo = await _cosmosService.ObterUsuarioPorIdAsync(id);
            if (alvo != null)
            {
                // Protege o Admin principal contra exclusão acidental
                if (alvo.Perfil == "Admin" && !User.IsInRole("Admin"))
                {
                    TempData["Erro"] = "Apenas um Administrador pode remover outro Administrador.";
                    return RedirectToAction(nameof(GerenciarUsuarios));
                }

                await _cosmosService.ExcluirUsuarioAsync(id);
                TempData["Sucesso"] = "Usuário removido com sucesso.";
            }
            return RedirectToAction(nameof(GerenciarUsuarios));
        }

        private async Task AutenticarCookieAsync(Usuario usuario, bool lembrarMe)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Email, usuario.Login),
                new Claim(ClaimTypes.Role, usuario.Perfil)
            };

            if (!string.IsNullOrEmpty(usuario.AtletaId))
            {
                claims.Add(new Claim("AtletaId", usuario.AtletaId));
            }

            var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identidade);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties { IsPersistent = lembrarMe });
        }
    }
}