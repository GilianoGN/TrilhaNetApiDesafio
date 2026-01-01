using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrilhaNetApiDesafio.Context;
using TrilhaNetApiDesafio.Models;

namespace TrilhaNetApiDesafio.Controllers
{
    public class TarefaController : Controller
    {
        private readonly OrganizadorContext _context;

        public TarefaController(OrganizadorContext context)
        {
            _context = context;
        }

        public IActionResult Criar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Criar(Tarefa tarefa)
        {
            if (ModelState.IsValid)
            {
                _context.Tarefas.Add(tarefa);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(tarefa);
        }

        public IActionResult Editar(int id)
        {
            var tarefa = _context.Tarefas.Find(id);
            if (tarefa == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(tarefa);
        }

        [HttpPost]
        public IActionResult Editar(Tarefa tarefa)
        {
            var tarefaExistente = _context.Tarefas.Find(tarefa.Id);
            if (tarefaExistente == null)
            {
                return RedirectToAction(nameof(Index));
            }

            tarefaExistente.Titulo = tarefa.Titulo;
            tarefaExistente.Descricao = tarefa.Descricao;
            tarefaExistente.Data = tarefa.Data;
            tarefaExistente.Status = tarefa.Status;

            _context.Tarefas.Update(tarefaExistente);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Detalhes(int id)
        {
            var tarefa = _context.Tarefas.Find(id);
            if (tarefa == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(tarefa);
        }

        public IActionResult Excluir(int id)
        {
            var tarefa = _context.Tarefas.Find(id);
            if (tarefa == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(tarefa);
        }

        [HttpPost]
        public IActionResult Excluir(Tarefa tarefa)
        {
            var tarefaExistente = _context.Tarefas.Find(tarefa.Id);
            if (tarefaExistente != null)
            {
                _context.Tarefas.Remove(tarefaExistente);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Index(
            string buscaTitulo, 
            string buscaDescricao, 
            EnumStatusTarefa? buscaStatus, 
            DateTime? dataInicio, 
            DateTime? dataFim)
        {
            var tarefas = _context.Tarefas.AsQueryable();

            // Filtro de Título
            if (!string.IsNullOrEmpty(buscaTitulo))
            {
                tarefas = tarefas.Where(x => x.Titulo.Contains(buscaTitulo));
            }

            // Filtro de Descrição
            if (!string.IsNullOrEmpty(buscaDescricao))
            {
                tarefas = tarefas.Where(x => x.Descricao.Contains(buscaDescricao));
            }

            // Filtro de Status
            if (buscaStatus.HasValue)
            {
                tarefas = tarefas.Where(x => x.Status == buscaStatus.Value);
            }

            // Filtro de Intervalo de Data
            if (dataInicio.HasValue)
            {
                tarefas = tarefas.Where(x => x.Data.Date >= dataInicio.Value.Date);
            }

            if (dataFim.HasValue)
            {
                tarefas = tarefas.Where(x => x.Data.Date <= dataFim.Value.Date);
            }

            return View(await tarefas.ToListAsync());
        }
    }
}