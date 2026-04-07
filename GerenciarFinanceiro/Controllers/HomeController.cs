using GerenciarFinanceiro.Data;
using GerenciarFinanceiro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace GerenciarFinanceiro.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppBDContext _context;

        public HomeController(AppBDContext context)
        {
            _context = context;
        }

        public IActionResult Index(string id)
        {
            var filtros = new Filtros(id);

            ViewBag.Filtros = filtros;
            ViewBag.Categorias = _context.Categorias.ToList();
            ViewBag.Transacao = _context.Transacao.ToList();
            ViewBag.DataOperacao = Filtros.ValoresDataOperacao ?? new Dictionary<string, string>();

            IQueryable<Financeiro> consulta = _context.Financas
                .Include(x => x.transacao)
                .Include(x => x.Categoria);

            if (filtros.TemCategoria && !string.IsNullOrEmpty(filtros.CategoriaId))
            {
                consulta = consulta.Where(c => c.CategoriaId == filtros.CategoriaId);
            }

            if (filtros.TemTransacao && !string.IsNullOrEmpty(filtros.TransacaoId))
            {
                consulta = consulta.Where(c => c.TransacaoId == filtros.TransacaoId);
            }

            if (filtros.TemData)
            {
                var hoje = DateTime.Today;

                if (filtros.EhPassado)
                {
                    consulta = consulta.Where(c => c.DataDaOperacao < hoje);
                }

                if (filtros.EhFuturo)
                {
                    consulta = consulta.Where(c => c.DataDaOperacao > hoje);
                }

                if (filtros.EhHoje)
                {
                    consulta = consulta.Where(c => c.DataDaOperacao == hoje);
                }
            }

            var financas = consulta
                .OrderBy(d => d.DataDaOperacao)
                .ToList();

            return View(financas);
        }
        public IActionResult AdicionarTransacao()
        {
            ViewBag.Categorias = _context.Categorias.ToList();
            ViewBag.Transacao = _context.Transacao.ToList();
            return View();
        }
        [HttpGet]
        public IActionResult Filtrar(string filtroCategoria, string filtroData, string filtroTransacao)
        {
            string id = $"{filtroCategoria}-{filtroData}-{filtroTransacao}";
            return RedirectToAction("Index", new { id = id });
        }
        [HttpPost]
        public IActionResult AdicionarCategoria(Categoria categoria)
        {
            if (ModelState.IsValid)
            {
                var categoriaBanco = new Categoria
                {
                    CategoriaId = categoria.Nome.ToLower(),
                    Nome = categoria.Nome
                };
                _context.Categorias.Add(categoriaBanco);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                return View(categoria);
            }
        }

        [HttpPost]
        public IActionResult AdicionarTransacao(Financeiro financeiro)
        {

            if (ModelState.IsValid)
            {

                _context.Financas.Add(financeiro);
                _context.SaveChanges();
                return RedirectToAction("Index");


            }
            else
            {
                ViewBag.Categorias = _context.Categorias.ToList();
                ViewBag.Transacao = _context.Transacao.ToList();
                return View(financeiro);
            }
        }

       public IActionResult RemoverTransicao(int id)
        {
            var financa = _context.Financas.Find(id);
            _context.Remove(financa);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult AdicionarCategoria()
        {
            var categoria = new Categoria { CategoriaId = "categoria" };
            return View(categoria);
        }

        public IActionResult SomatoriaValores()
        {
            var resultados = from g in _context.Financas.Include(x => x.Categoria)
                                                        .Include(x => x.transacao)
                                                        .ToList()
                             group g by new { g.CategoriaId } into total
                             select new
                             {
                                 CategoriaNome = total.First().Categoria.Nome,
                                 TransacaoNome= total.First().transacao.NomeTransacao,
                                 DataOperacao = total.First().DataDaOperacao,
                                 Total = total.Sum(c => c.Valor)
                             };

            var ganhos = _context.Financas.Include(x => x.Categoria)
                                           .Include(x => x.transacao)
                                           .Where(x => x.TransacaoId == "ganho")
                                           .Sum(x => x.Valor);

            var gastos = _context.Financas.Include(x => x.Categoria)
                                           .Include(x => x.transacao)
                                           .Where(x => x.TransacaoId == "gasto")
                                           .Sum(x => x.Valor);

            var diferenca = ganhos - gastos;

            List<RegistrosFinanceiros> registros = new List<RegistrosFinanceiros>();

            foreach (var resultado in resultados) {
                var registro = new RegistrosFinanceiros()
                {
                    CategoriaNome = resultado.CategoriaNome,
                    TransacaoNome = resultado.TransacaoNome,
                    DataOperacao = resultado.DataOperacao.ToString("dd/MM/yyyy"),
                    ValorCategoria = resultado.Total.ToString("F"),
                    Ganhos = ganhos.ToString("F"),
                    Gastos = gastos.ToString("F"),
                    Diferenca = diferenca.ToString("F")



                };
                registros.Add(registro);
                    
              }
                return View(registros);
        }

        }
    }
