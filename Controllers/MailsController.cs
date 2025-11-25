using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Services;
using Restaurant.ViewModels.MailViewModel;

public class MailsController : Controller
{
    private readonly IUnitOfWork _unit;
    private readonly EmailService _emailService;
    private readonly IMapper _mapper;

    public MailsController(IUnitOfWork unitOfWork, EmailService emailService, IMapper mapper)
    {
        _unit = unitOfWork;
        _emailService = emailService;
        _mapper = mapper;
    }

    // GET: /Mails
    [Authorize(Roles = "Eigenaar")]
    public IActionResult Index()
    {
        var mails = _unit.Mails.GetAll()
            .Select(m => _mapper.Map<MailViewModel>(m))
            .ToList();

        var model = new MailListViewModel
        {
            Mails = mails
        };

        return View(model);
    }

    // GET: /Mails/Create
    [Authorize(Roles = "Eigenaar")]
    public IActionResult Create() => View(new MailViewModel());

    // POST: /Mails/Create
    [Authorize(Roles = "Eigenaar")]
    [HttpPost]
    public IActionResult Create(MailViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var model = _mapper.Map<Restaurant.Models.Mail>(vm);
        _unit.Mails.Add(model);
        _unit.Save();

        return RedirectToAction(nameof(Index));
    }

    // GET: /Mails/Edit/{id}
    [Authorize(Roles = "Eigenaar")]
    public IActionResult Edit(int id)
    {
        var mail = _unit.Mails.Get(id);
        if (mail == null) return NotFound();

        return View(_mapper.Map<MailViewModel>(mail));
    }

    // POST: /Mails/Edit
    [Authorize(Roles = "Eigenaar")]
    [HttpPost]
    public IActionResult Edit(MailViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var mail = _mapper.Map<Restaurant.Models.Mail>(vm);
        _unit.Mails.Update(mail);
        _unit.Save();

        return RedirectToAction(nameof(Index));
    }

    // GET: /Mails/Delete/{id}
    [Authorize(Roles = "Eigenaar")]
    public IActionResult Delete(int id)
    {
        var mail = _unit.Mails.Get(id);
        if (mail == null) return NotFound();

        _unit.Mails.Delete(id);
        _unit.Save();

        return RedirectToAction(nameof(Index));
    }

    // GET: /Mails/Send/{id}
    [Authorize(Roles = "Eigenaar")]
    public IActionResult Send(int id)
    {
        var mail = _unit.Mails.Get(id);
        if (mail == null) return NotFound();

        return View(_mapper.Map<SendMailViewModel>(mail));
    }

    // POST: /Mails/Send
    [Authorize(Roles = "Eigenaar")]
    [HttpPost]
    public IActionResult Send(SendMailViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var mail = _unit.Mails.Get(vm.Id);
        if (mail == null) return NotFound();

        var success = _emailService.SendEmail(vm.Ontvanger, mail.Onderwerp, mail.Body);

        TempData["Message"] = success
            ? "Email succesvol verzonden!"
            : "❌ Er ging iets mis bij het verzenden.";

        return RedirectToAction(nameof(Index));
    }
}
